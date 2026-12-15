import type { FastifyError, FastifyReply, FastifyRequest } from 'fastify';
import { zapisiLog } from './logiranje';

export class NapakaStoritve extends Error {
  storitev: string;

  constructor(storitev: string, vzrok?: unknown) {
    super(`Storitev ${storitev} trenutno ni na voljo.`, { cause: vzrok });
    this.storitev = storitev;
  }
}

function opisVzroka(vzrok: unknown) {
  return vzrok instanceof Error ? vzrok.message : String(vzrok);
}

export function posljiNapako(reply: FastifyReply, status: number, napaka: string, sporocilo: string) {
  return reply.code(status).send({ napaka, sporocilo });
}

export function obravnavaNapak(error: FastifyError, request: FastifyRequest, reply: FastifyReply) {
  if (error instanceof NapakaStoritve) {
    zapisiLog(request, 'ERROR', `${error.message} Vzrok: ${opisVzroka(error.cause)}`);
    return posljiNapako(reply, 503, 'STORITEV_NI_NA_VOLJO', error.message);
  }

  if (error.validation) {
    return posljiNapako(reply, 400, 'NEVELJAVNA_ZAHTEVA', error.message);
  }
  
  if (error.code === '23505') {
    return posljiNapako(reply, 409, 'ZE_OBSTAJA', 'Zapis s temi podatki že obstaja.');
  }
  if (error.code === '23P01') {
    return posljiNapako(reply, 409, 'TERMIN_ZASEDEN', 'V dvorani je v tem času že druga projekcija.');
  }
  if (error.code === '23503') {
    const podrobnosti = (error as { detail?: string }).detail ?? '';

    if (podrobnosti.includes('is not present')) {
      return posljiNapako(reply, 404, 'NI_NAJDENO', 'Povezan zapis (dvorana) ne obstaja.');
    }
    
    return posljiNapako(reply, 409, 'V_UPORABI', 'Zapis je povezan z drugimi podatki.');
  }
  if (error.code === '23514') {
    return posljiNapako(reply, 400, 'NEVELJAVNA_ZAHTEVA', 'Podatki niso veljavni.');
  }
  
  if (error.statusCode && error.statusCode < 500) {
    return posljiNapako(reply, error.statusCode, 'NEVELJAVNA_ZAHTEVA', error.message);
  }
  zapisiLog(request, 'ERROR', `Nepričakovana napaka: ${error.message}`);
  console.error(error.stack);
  return posljiNapako(reply, 500, 'NAPAKA_STREZNIKA', 'Prišlo je do nepričakovane napake.');
}

export function niNajdeno(request: FastifyRequest, reply: FastifyReply) {
  return posljiNapako(reply, 404, 'NI_NAJDENO', `Pot ${request.method} ${request.url} ne obstaja.`);
}