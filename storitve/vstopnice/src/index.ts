import { zgradiAplikacijo } from './app';
import { pool } from './db/pool';
import { ustvariTabele } from './db/tabele';

async function zagon() {
  const skrivnost = process.env.JWT_SECRET;
  if (!skrivnost || skrivnost.length < 32) {
    throw new Error('JWT_SECRET mora imeti vsaj 32 znakov.');
  }
  if (!process.env.DATABASE_URL) {
    throw new Error('Manjka DATABASE_URL.');
  }
  if (!process.env.PROJEKCIJE_URL) {
    throw new Error('Manjka PROJEKCIJE_URL.');
  }
  if (!process.env.OBVESTILA_URL) {
    throw new Error('Manjka OBVESTILA_URL.');
  }

  await pool.query(ustvariTabele);

  const app = await zgradiAplikacijo();
  await app.listen({ host: '0.0.0.0', port: Number(process.env.PORT ?? 3000) });

  for (const signal of ['SIGINT', 'SIGTERM'] as const) {
    process.once(signal, () => {
      app.close().then(() => process.exit(0));
    });
  }
}

zagon().catch(async (napaka) => {
  console.error('Zagon ni uspel:', napaka);
  await pool.end().catch(() => {});
  process.exit(1);
});