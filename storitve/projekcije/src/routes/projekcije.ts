import type { FastifyPluginAsync } from 'fastify';
import { pool } from '../db/pool';
import { preveriZeton, zahtevajVlogo } from '../auth/jwt';
import { posljiNapako } from '../napake';
import * as sheme from '../sheme/projekcije';
import { pridobiFilm } from '../storitve/filmi';
import { zapisiLog } from '../logiranje';

interface IdParams { id: number }
interface Filtri { filmId?: number; dvoranaId?: number }
interface VnosProjekcije {
  filmId: number;
  dvoranaId: number;
  zacetek: string;
  cena: number;
}

const IZBOR = `
  p.id,
  p.film_id     AS "filmId",
  p.film_naslov AS "filmNaslov",
  p.dvorana_id  AS "dvoranaId",
  p.zacetek,
  p.konec,
  p.cena::float8 AS cena,
  json_build_object(
    'id', d.id, 'ime', d.ime, 'vrste', d.vrste, 'sedezevVVrsti', d.sedezev_v_vrsti
  ) AS dvorana`;

const NI_PROJEKCIJE = 'Projekcija s tem id-jem ne obstaja.';

const projekcijeRoutes: FastifyPluginAsync = async (app) => {
  app.addHook('onRequest', preveriZeton);
  const samoAdmin = zahtevajVlogo('admin');

  app.get<{ Querystring: Filtri }>('/projekcije', { schema: sheme.seznamProjekcij }, async (request) => {
    const { filmId, dvoranaId } = request.query;
    const pogoji: string[] = [];
    const vrednosti: number[] = [];

    if (filmId) {
      vrednosti.push(filmId);
      pogoji.push(`p.film_id = $${vrednosti.length}`);
    }
    if (dvoranaId) {
      vrednosti.push(dvoranaId);
      pogoji.push(`p.dvorana_id = $${vrednosti.length}`);
    }
    const where = pogoji.length > 0 ? `WHERE ${pogoji.join(' AND ')}` : '';

    const { rows } = await pool.query(
      `SELECT ${IZBOR} FROM projekcije p JOIN dvorane d ON d.id = p.dvorana_id
       ${where} ORDER BY p.zacetek`,
      vrednosti,
    );
    return rows;
  });

  app.get<{ Params: IdParams }>('/projekcije/:id', { schema: sheme.enaProjekcija }, async (request, reply) => {
    const { rows } = await pool.query(
      `SELECT ${IZBOR} FROM projekcije p JOIN dvorane d ON d.id = p.dvorana_id WHERE p.id = $1`,
      [request.params.id],
    );
    if (rows.length === 0) return posljiNapako(reply, 404, 'NI_NAJDENO', NI_PROJEKCIJE);
    return rows[0];
  });

  app.post<{ Body: VnosProjekcije }>(
    '/projekcije',
    { schema: sheme.ustvariProjekcijo, onRequest: samoAdmin },
    async (request, reply) => {
      const { filmId, dvoranaId, zacetek, cena } = request.body;

      const film = await pridobiFilm(filmId, request);
      if (!film) return posljiNapako(reply, 404, 'NI_NAJDENO', 'Film ne obstaja.');

      const { rows } = await pool.query(
        `WITH nova AS (
           INSERT INTO projekcije (film_id, film_naslov, dvorana_id, zacetek, konec, cena)
           VALUES ($1, $2, $3, $4::timestamptz, $4::timestamptz + make_interval(mins => $5), $6)
           RETURNING *
         )
         SELECT ${IZBOR} FROM nova p JOIN dvorane d ON d.id = p.dvorana_id`,
        [filmId, film.naslov, dvoranaId, zacetek, film.trajanjeMinut, cena],
      );
      zapisiLog(request, 'INFO', `Ustvarjena projekcija ${rows[0].id} (film ${filmId}, dvorana ${dvoranaId})`);
      return reply.code(201).header('Location', `/projekcije/${rows[0].id}`).send(rows[0]);
    },
  );

  app.put<{ Params: IdParams; Body: VnosProjekcije }>(
    '/projekcije/:id',
    { schema: sheme.posodobiProjekcijo, onRequest: samoAdmin },
    async (request, reply) => {
      const { filmId, dvoranaId, zacetek, cena } = request.body;

      const film = await pridobiFilm(filmId, request);
      if (!film) return posljiNapako(reply, 404, 'NI_NAJDENO', 'Film ne obstaja.');

      const { rows } = await pool.query(
        `WITH posodobljena AS (
           UPDATE projekcije
           SET film_id = $1, film_naslov = $2, dvorana_id = $3,
               zacetek = $4::timestamptz,
               konec   = $4::timestamptz + make_interval(mins => $5),
               cena    = $6
           WHERE id = $7
           RETURNING *
         )
         SELECT ${IZBOR} FROM posodobljena p JOIN dvorane d ON d.id = p.dvorana_id`,
        [filmId, film.naslov, dvoranaId, zacetek, film.trajanjeMinut, cena, request.params.id],
      );
      if (rows.length === 0) return posljiNapako(reply, 404, 'NI_NAJDENO', NI_PROJEKCIJE);
      zapisiLog(request, 'INFO', `Posodobljena projekcija ${request.params.id} (film ${filmId}, dvorana ${dvoranaId})`);
      return rows[0];
    },
  );

  app.delete<{ Params: IdParams }>(
    '/projekcije/:id',
    { schema: sheme.izbrisiProjekcijo, onRequest: samoAdmin },
    async (request, reply) => {
      const { rowCount } = await pool.query('DELETE FROM projekcije WHERE id = $1', [request.params.id]);
      if (rowCount === 0) return posljiNapako(reply, 404, 'NI_NAJDENO', NI_PROJEKCIJE);
      zapisiLog(request, 'INFO', `Izbrisana projekcija ${request.params.id}`);
      return reply.code(204).send();
    },
  );
};

export default projekcijeRoutes;