import jwt from 'jsonwebtoken';
import type { FastifyReply, FastifyRequest } from 'fastify';
import { posljiNapako } from '../napake';
import type { UporabnikZeton } from '../tipi';

export async function preveriZeton(request: FastifyRequest, reply: FastifyReply) {
  const ujemanje = /^Bearer\s+(\S+)$/i.exec(request.headers.authorization ?? '');
  if (!ujemanje) {
    return posljiNapako(reply, 401, 'NI_ZETONA', 'Manjka dostopni žeton.');
  }

  try {
    const vsebina = jwt.verify(ujemanje[1], process.env.JWT_SECRET!, { algorithms: ['HS256'] });
        if (typeof vsebina === 'string' || !Number.isInteger(Number(vsebina.sub))) {
      return posljiNapako(reply, 401, 'NEVELJAVEN_ZETON', 'Neveljaven dostopni žeton.');
    }
    request.uporabnik = vsebina as UporabnikZeton;
  } catch {
    return posljiNapako(reply, 401, 'NEVELJAVEN_ZETON', 'Neveljaven ali potekel dostopni žeton.');
  }
}

export function zahtevajVlogo(vloga: string) {
  return async function (request: FastifyRequest, reply: FastifyReply) {
    if (request.uporabnik?.vloga !== vloga) {
      return posljiNapako(reply, 403, 'PREPOVEDANO', 'Za to dejanje nimate pravic.');
    }
  };
}

export function idUporabnika(request: Pick<FastifyRequest, 'uporabnik'>): number {
  return Number(request.uporabnik!.sub);
}

export function jeAdmin(request: Pick<FastifyRequest, 'uporabnik'>): boolean {
  return request.uporabnik?.vloga === 'admin';
}