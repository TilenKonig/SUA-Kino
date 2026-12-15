import type { FastifyPluginAsync, FastifyReply, FastifyRequest } from 'fastify';
import { pool } from '../db/pool';
import { preveriZeton, zahtevajVlogo, idUporabnika, jeAdmin } from '../auth/jwt';
import { posljiNapako } from '../napake';
import { pridobiProjekcijo, type Projekcija } from '../storitve/projekcije';
import { posljiObvestilo, sporociloNakupa } from '../storitve/obvestila';
import * as sheme from '../sheme/vstopnice';
import { zapisiLog } from '../logiranje';

interface IdParams { id: number }
interface ProjekcijaParams { projekcijaId: number }
interface Sedez { vrsta: number; sedez: number }
interface Nakup extends Sedez { projekcijaId: number; uporabnikId?: number }
interface SkupinskiNakup { projekcijaId: number; sedezi: Sedez[]; uporabnikId?: number }
interface Filter { uporabnikId?: number }

const STOLPCI = `
  id,
  uporabnik_id  AS "uporabnikId",
  projekcija_id AS "projekcijaId",
  vrsta,
  sedez,
  cena::float8  AS cena,
  unovcena,
  ustvarjeno`;

const NI_VSTOPNICE = 'Vstopnica s tem id-jem ne obstaja.';

function tujUporabnik(request: Pick<FastifyRequest, 'uporabnik'>, poslan?: number) {
  return poslan !== undefined && poslan !== idUporabnika(request);
}

function prepovedanTujUporabnik(reply: FastifyReply) {
  return posljiNapako(reply, 403, 'PREPOVEDANO', 'uporabnikId se ne ujema s prijavljenim uporabnikom.');
}

function napakaProjekcije(reply: FastifyReply, projekcija: Projekcija | null, sedezi: Sedez[]) {
  if (!projekcija) {
    return posljiNapako(reply, 404, 'NI_NAJDENO', 'Projekcija ne obstaja.');
  }
  if (new Date(projekcija.zacetek) <= new Date()) {
    return posljiNapako(reply, 409, 'PROJEKCIJA_ZE_ZACELA', 'Projekcija se je že začela.');
  }
  const { vrste, sedezevVVrsti } = projekcija.dvorana;
  const zunaj = sedezi.find((s) => s.vrsta > vrste || s.sedez > sedezevVVrsti);
  if (zunaj) {
    return posljiNapako(
      reply, 400, 'SEDEZ_NE_OBSTAJA',
      `Sedež ${zunaj.vrsta}/${zunaj.sedez} ni v dvorani (${vrste} vrst × ${sedezevVVrsti} sedežev).`,
    );
  }
  return null;
}

const vstopniceRoutes: FastifyPluginAsync = async (app) => {
  app.addHook('onRequest', preveriZeton);
  const samoAdmin = zahtevajVlogo('admin');

  // ---------- GET ----------

  app.get<{ Querystring: Filter }>('/vstopnice', { schema: sheme.mojeVstopnice }, async (request, reply) => {
    if (tujUporabnik(request, request.query.uporabnikId)) return prepovedanTujUporabnik(reply);

    const { rows } = await pool.query(
      `SELECT ${STOLPCI} FROM vstopnice WHERE uporabnik_id = $1 ORDER BY ustvarjeno DESC`,
      [idUporabnika(request)],
    );
    return rows;
  });

  app.get<{ Params: IdParams }>('/vstopnice/:id', { schema: sheme.enaVstopnica }, async (request, reply) => {
    const { rows } = await pool.query(`SELECT ${STOLPCI} FROM vstopnice WHERE id = $1`, [request.params.id]);
    const vstopnica = rows[0];
    if (!vstopnica) return posljiNapako(reply, 404, 'NI_NAJDENO', NI_VSTOPNICE);
    if (vstopnica.uporabnikId !== idUporabnika(request) && !jeAdmin(request)) {
      return posljiNapako(reply, 403, 'PREPOVEDANO', 'To ni vaša vstopnica.');
    }
    return vstopnica;
  });

  app.get<{ Params: ProjekcijaParams }>(
    '/vstopnice/projekcija/:projekcijaId/zasedeni',
    { schema: sheme.zasedeniSedezi },
    async (request) => {
      const { projekcijaId } = request.params;
      const { rows } = await pool.query(
        'SELECT vrsta, sedez FROM vstopnice WHERE projekcija_id = $1 ORDER BY vrsta, sedez',
        [projekcijaId],
      );
      return { projekcijaId, zasedeni: rows };
    },
  );

  // ---------- POST ----------

  app.post<{ Body: Nakup }>('/vstopnice', { schema: sheme.nakup }, async (request, reply) => {
    const { projekcijaId, vrsta, sedez, uporabnikId } = request.body;
    if (tujUporabnik(request, uporabnikId)) return prepovedanTujUporabnik(reply);

    const projekcija = await pridobiProjekcijo(projekcijaId, request);
    const napaka = napakaProjekcije(reply, projekcija, [{ vrsta, sedez }]);
    if (napaka) return napaka;

    const { rows } = await pool.query(
      `INSERT INTO vstopnice (uporabnik_id, projekcija_id, vrsta, sedez, cena)
       VALUES ($1, $2, $3, $4, $5) RETURNING ${STOLPCI}`,
      [idUporabnika(request), projekcijaId, vrsta, sedez, projekcija!.cena],
    );
    zapisiLog(
      request, 'INFO',
      `Kupljena vstopnica ${rows[0].id} (projekcija ${projekcijaId}, vrsta ${vrsta}, sedež ${sedez}, uporabnik ${idUporabnika(request)})`,
    );

    await posljiObvestilo(
      idUporabnika(request),
      sporociloNakupa(projekcija!, [{ vrsta, sedez }]),
      request,
    );

    return reply.code(201).header('Location', `/vstopnice/${rows[0].id}`).send(rows[0]);
  });

  app.post<{ Body: SkupinskiNakup }>('/vstopnice/skupinski', { schema: sheme.skupinskiNakup }, async (request, reply) => {
    const { projekcijaId, sedezi, uporabnikId } = request.body;
    if (tujUporabnik(request, uporabnikId)) return prepovedanTujUporabnik(reply);

    const razlicni = new Set(sedezi.map((s) => `${s.vrsta}-${s.sedez}`));
    if (razlicni.size !== sedezi.length) {
      return posljiNapako(reply, 400, 'PODVOJEN_SEDEZ', 'Isti sedež je v zahtevi naveden večkrat.');
    }

    const projekcija = await pridobiProjekcijo(projekcijaId, request);
    const napaka = napakaProjekcije(reply, projekcija, sedezi);
    if (napaka) return napaka;

    const { rows } = await pool.query(
      `INSERT INTO vstopnice (uporabnik_id, projekcija_id, vrsta, sedez, cena)
       SELECT $1, $2, s.vrsta, s.sedez, $5
       FROM unnest($3::int[], $4::int[]) AS s(vrsta, sedez)
       RETURNING ${STOLPCI}`,
      [
        idUporabnika(request),
        projekcijaId,
        sedezi.map((s) => s.vrsta),
        sedezi.map((s) => s.sedez),
        projekcija!.cena,
      ],
    );
    zapisiLog(
      request, 'INFO',
      `Skupinski nakup ${rows.length} vstopnic (projekcija ${projekcijaId}, uporabnik ${idUporabnika(request)})`,
    );

    await posljiObvestilo(
      idUporabnika(request),
      sporociloNakupa(projekcija!, sedezi),
      request,
    );
    return reply.code(201).send(rows);
  });

  // ---------- PUT ----------

  app.put<{ Params: IdParams; Body: Sedez }>('/vstopnice/:id', { schema: sheme.zamenjavaSedeza }, async (request, reply) => {
    const { vrsta, sedez } = request.body;
    const { rows: obstojece } = await pool.query(`SELECT ${STOLPCI} FROM vstopnice WHERE id = $1`, [request.params.id]);
    const vstopnica = obstojece[0];

    if (!vstopnica) return posljiNapako(reply, 404, 'NI_NAJDENO', NI_VSTOPNICE);
    if (vstopnica.uporabnikId !== idUporabnika(request) && !jeAdmin(request)) {
      return posljiNapako(reply, 403, 'PREPOVEDANO', 'To ni vaša vstopnica.');
    }
    if (vstopnica.unovcena) {
      return posljiNapako(reply, 409, 'ZE_UNOVCENA', 'Unovčene vstopnice ni mogoče spreminjati.');
    }

    const projekcija = await pridobiProjekcijo(vstopnica.projekcijaId, request);
    const napaka = napakaProjekcije(reply, projekcija, [{ vrsta, sedez }]);
    if (napaka) return napaka;

    const { rows } = await pool.query(
      `UPDATE vstopnice SET vrsta = $1, sedez = $2
       WHERE id = $3 AND unovcena = false RETURNING ${STOLPCI}`,
      [vrsta, sedez, request.params.id],
    );
    if (rows.length === 0) {
      return posljiNapako(reply, 409, 'ZE_UNOVCENA', 'Unovčene vstopnice ni mogoče spreminjati.');
    }
    zapisiLog(
      request, 'INFO',
      `Zamenjan sedež vstopnice ${request.params.id}: ${vstopnica.vrsta}/${vstopnica.sedez} -> ${vrsta}/${sedez}`,
    );
    return rows[0];
  });

  app.put<{ Params: IdParams }>(
    '/vstopnice/:id/unovci',
    { schema: sheme.unovcenje, onRequest: samoAdmin },
    async (request, reply) => {
      const { rows } = await pool.query(
        `UPDATE vstopnice SET unovcena = true
         WHERE id = $1 AND unovcena = false RETURNING ${STOLPCI}`,
        [request.params.id],
      );
      if (rows.length > 0) {
        zapisiLog(request, 'INFO', `Unovčena vstopnica ${request.params.id}`);
        return rows[0];
      }

      const { rowCount } = await pool.query('SELECT 1 FROM vstopnice WHERE id = $1', [request.params.id]);
      if (rowCount === 0) return posljiNapako(reply, 404, 'NI_NAJDENO', NI_VSTOPNICE);
      return posljiNapako(reply, 409, 'ZE_UNOVCENA', 'Vstopnica je že unovčena.');
    },
  );

  // ---------- DELETE (samo admin; uporabnik vstopnice ne more preklicati) ----------

  app.delete<{ Params: IdParams }>(
    '/vstopnice/:id',
    { schema: sheme.izbrisVstopnice, onRequest: samoAdmin },
    async (request, reply) => {
      const { rowCount } = await pool.query('DELETE FROM vstopnice WHERE id = $1', [request.params.id]);
      if (rowCount === 0) return posljiNapako(reply, 404, 'NI_NAJDENO', NI_VSTOPNICE);
      zapisiLog(request, 'INFO', `Izbrisana vstopnica ${request.params.id}`);
      return reply.code(204).send();
    },
  );

  app.delete<{ Params: ProjekcijaParams }>(
    '/vstopnice/projekcija/:projekcijaId',
    { schema: sheme.izbrisVstopnicProjekcije, onRequest: samoAdmin },
    async (request, reply) => {
      const { rowCount } = await pool.query('DELETE FROM vstopnice WHERE projekcija_id = $1', [request.params.projekcijaId]);
      zapisiLog(request, 'INFO', `Izbrisanih ${rowCount ?? 0} vstopnic projekcije ${request.params.projekcijaId}`);
      return reply.code(204).send();
    },
  );
};

export default vstopniceRoutes;