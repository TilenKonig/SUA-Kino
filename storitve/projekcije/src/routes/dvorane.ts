import type { FastifyPluginAsync } from 'fastify';
import { pool } from '../db/pool';
import { preveriZeton, zahtevajVlogo } from '../auth/jwt';
import { posljiNapako } from '../napake';
import * as sheme from '../sheme/dvorane';
import { zapisiLog } from '../logiranje';

interface IdParams { id: number }
interface VnosDvorane { ime: string; vrste: number; sedezevVVrsti: number }
const STOLPCI = `id, ime, vrste, sedezev_v_vrsti AS "sedezevVVrsti"`;
const NI_DVORANE = 'Dvorana s tem id-jem ne obstaja.';

const dvoraneRoutes: FastifyPluginAsync = async (app) => {
  app.addHook('onRequest', preveriZeton);
  const samoAdmin = zahtevajVlogo('admin');

  app.get('/dvorane', { schema: sheme.seznamDvoran }, async () => {
    const { rows } = await pool.query(`SELECT ${STOLPCI} FROM dvorane ORDER BY id`);
    return rows;
  });

  app.get<{ Params: IdParams }>('/dvorane/:id', { schema: sheme.enaDvorana }, async (request, reply) => {
    const { rows } = await pool.query(`SELECT ${STOLPCI} FROM dvorane WHERE id = $1`, [request.params.id]);
    if (rows.length === 0) return posljiNapako(reply, 404, 'NI_NAJDENO', NI_DVORANE);
    return rows[0];
  });

  app.post<{ Body: VnosDvorane }>(
    '/dvorane',
    { schema: sheme.ustvariDvorano, onRequest: samoAdmin },
    async (request, reply) => {
      const { ime, vrste, sedezevVVrsti } = request.body;
      const { rows } = await pool.query(
        `INSERT INTO dvorane (ime, vrste, sedezev_v_vrsti) VALUES ($1, $2, $3) RETURNING ${STOLPCI}`,
        [ime.trim(), vrste, sedezevVVrsti],
      );
      zapisiLog(request, 'INFO', `Ustvarjena dvorana ${rows[0].id} (${vrste} × ${sedezevVVrsti})`);
      return reply.code(201).header('Location', `/dvorane/${rows[0].id}`).send(rows[0]);
    },
  );

  app.put<{ Params: IdParams; Body: VnosDvorane }>(
    '/dvorane/:id',
    { schema: sheme.posodobiDvorano, onRequest: samoAdmin },
    async (request, reply) => {
      const { ime, vrste, sedezevVVrsti } = request.body;
      const { rows } = await pool.query(
        `UPDATE dvorane SET ime = $1, vrste = $2, sedezev_v_vrsti = $3
         WHERE id = $4 RETURNING ${STOLPCI}`,
        [ime.trim(), vrste, sedezevVVrsti, request.params.id],
      );
      if (rows.length === 0) return posljiNapako(reply, 404, 'NI_NAJDENO', NI_DVORANE);
      zapisiLog(request, 'INFO', `Posodobljena dvorana ${request.params.id}`);
      return rows[0];
    },
  );

  app.delete<{ Params: IdParams }>(
    '/dvorane/:id',
    { schema: sheme.izbrisiDvorano, onRequest: samoAdmin },
    async (request, reply) => {
      const { rowCount } = await pool.query('DELETE FROM dvorane WHERE id = $1', [request.params.id]);
      if (rowCount === 0) return posljiNapako(reply, 404, 'NI_NAJDENO', NI_DVORANE);
      zapisiLog(request, 'INFO', `Izbrisana dvorana ${request.params.id}`);
      return reply.code(204).send();
    },
  );
};

export default dvoraneRoutes;