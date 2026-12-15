import { zgradiAplikacijo } from './app';
import { pool } from './db/pool';
import { ustvariTabele } from './db/tabele';
import { poveziRabbitMQ, zapisiSistemskiLog } from './logiranje';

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

  // Brez RabbitMQ storitev deluje naprej, logi gredo samo v konzolo.
  if (process.env.RABBITMQ_URL) {
    await poveziRabbitMQ(process.env.RABBITMQ_URL);
  } else {
    zapisiSistemskiLog('WARN', 'RABBITMQ_URL ni nastavljen, logi se izpisujejo samo v konzolo.');
  }

  const app = await zgradiAplikacijo();
  const port = Number(process.env.PORT ?? 3000);
  await app.listen({ host: '0.0.0.0', port });
  zapisiSistemskiLog('INFO', `Vstopnice poslušajo na vratih ${port}.`);

  for (const signal of ['SIGINT', 'SIGTERM'] as const) {
    process.once(signal, () => {
      app.close().then(() => process.exit(0));
    });
  }
}

zagon().catch(async (napaka) => {
  zapisiSistemskiLog('ERROR', `Zagon ni uspel: ${napaka instanceof Error ? napaka.message : napaka}`);
  await pool.end().catch(() => {});
  process.exit(1);
});