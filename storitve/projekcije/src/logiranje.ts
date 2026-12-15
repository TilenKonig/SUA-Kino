import { connect, type Channel, type ChannelModel, type RecoveringChannelModel } from 'amqplib';
import type { FastifyRequest } from 'fastify';

// Dogovor iz storitve logi (storitve/logi/README.md): fanout exchange kino.logs, JSON sporočila.
const APLIKACIJA = 'projekcije';
const EXCHANGE = 'kino.logs';
const NAJVEC_V_CAKANJU = 1000;

export type TipLoga = 'INFO' | 'WARN' | 'ERROR';

interface Log {
  timestamp: string;
  logType: TipLoga;
  url: string;
  correlationId: string;
  application: string;
  message: string;
}

let povezava: RecoveringChannelModel | null = null;
let kanal: Channel | null = null;
// Logi, ki nastanejo, ko RabbitMQ ni dosegljiv; pošljejo se ob ponovni povezavi.
const vCakanju: Log[] = [];

// 2026-12-15 16:26:04,797 (UTC)
function casZaIzpis(timestamp: string) {
  return timestamp.slice(0, 23).replace('T', ' ').replace('.', ',');
}

function izpisi(log: Pick<Log, 'timestamp' | 'logType' | 'url' | 'correlationId' | 'message'>) {
  const vrstica =
    `${casZaIzpis(log.timestamp)} ${log.logType} ${log.url} ` +
    `Correlation: ${log.correlationId} [${APLIKACIJA}] - <* ${log.message} *>`;
  if (log.logType === 'ERROR') console.error(vrstica);
  else if (log.logType === 'WARN') console.warn(vrstica);
  else console.log(vrstica);
}

function objavi(log: Log): boolean {
  if (!kanal) return false;
  try {
    kanal.publish(EXCHANGE, '', Buffer.from(JSON.stringify(log), 'utf-8'), {
      persistent: true,
      contentType: 'application/json',
      contentEncoding: 'utf-8',
      correlationId: log.correlationId,
      appId: APLIKACIJA,
    });
    return true;
  } catch {
    return false;
  }
}

function posljiCakajoce() {
  while (vCakanju.length > 0 && objavi(vCakanju[0])) {
    vCakanju.shift();
  }
}

// Log, vezan na HTTP zahtevo: izpiše se v konzolo in pošlje v RabbitMQ.
export function zapisiLog(request: FastifyRequest, tip: TipLoga, sporocilo: string) {
  const pot = request.url.split('?')[0];
  const log: Log = {
    timestamp: new Date().toISOString(),
    logType: tip,
    url: `${request.protocol}://${request.host}${pot}`,
    correlationId: request.id,
    application: APLIKACIJA,
    message: sporocilo,
  };
  izpisi(log);

  if (!objavi(log)) {
    if (vCakanju.length >= NAJVEC_V_CAKANJU) vCakanju.shift();
    vCakanju.push(log);
  }
}

// Dogodki brez zahteve (zagon, povezava z RabbitMQ) gredo samo v konzolo.
export function zapisiSistemskiLog(tip: TipLoga, sporocilo: string) {
  izpisi({ timestamp: new Date().toISOString(), logType: tip, url: '-', correlationId: '-', message: sporocilo });
}

// Glave za klic druge storitve: isti Correlation-ID in isti JWT.
export function glaveZaKlic(request: FastifyRequest): Record<string, string> {
  return {
    'Correlation-ID': request.id,
    ...(request.headers.authorization ? { Authorization: request.headers.authorization } : {}),
  };
}

export async function poveziRabbitMQ(url: string) {
  povezava = await connect(url, {
    recovery: {
      waitForConnect: false,
      maxDelay: 10_000,
      setup: async (model: ChannelModel) => {
        const nov = await model.createChannel();
        await nov.assertExchange(EXCHANGE, 'fanout', { durable: true });
        nov.on('error', (napaka: Error) => zapisiSistemskiLog('WARN', `Napaka kanala RabbitMQ: ${napaka.message}`));
        nov.on('close', () => {
          if (kanal === nov) kanal = null;
        });
        kanal = nov;
        posljiCakajoce();
      },
    },
  });

  povezava.on('connect', () => zapisiSistemskiLog('INFO', `Povezava z RabbitMQ vzpostavljena (exchange ${EXCHANGE})`));
  povezava.on('disconnect', (napaka) => {
    kanal = null;
    zapisiSistemskiLog('WARN', `Povezava z RabbitMQ prekinjena: ${napaka.message}`);
  });
  povezava.on('connect-failed', (napaka) => zapisiSistemskiLog('WARN', `RabbitMQ ni dosegljiv: ${napaka.message}`));
  povezava.on('error', (napaka) => zapisiSistemskiLog('ERROR', `Napaka RabbitMQ: ${napaka.message}`));
}

export async function zapriRabbitMQ() {
  await povezava?.close().catch(() => {});
  povezava = null;
  kanal = null;
}
