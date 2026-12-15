import type { FastifyRequest } from 'fastify';
import { NapakaStoritve } from '../napake';
import { glaveZaKlic, zapisiLog } from '../logiranje';

export interface Projekcija {
  id: number;
  zacetek: string;
  cena: number;
  dvorana: { vrste: number; sedezevVVrsti: number };
  filmNaslov?: string;
}

const TIMEOUT_MS = 3000;

export async function pridobiProjekcijo(projekcijaId: number, request: FastifyRequest): Promise<Projekcija | null> {
  const url = `${process.env.PROJEKCIJE_URL}/projekcije/${projekcijaId}`;
  zapisiLog(request, 'INFO', `Klic storitve Projekcije GET ${url}`);

  let odgovor: Response;
  try {
    odgovor = await fetch(url, {
      headers: glaveZaKlic(request),
      signal: AbortSignal.timeout(TIMEOUT_MS),
    });
  } catch (napaka) {
    throw new NapakaStoritve('Projekcije', napaka);
  }

  if (odgovor.status === 404) {
    zapisiLog(request, 'WARN', `Projekcija ${projekcijaId} ne obstaja (Projekcije so vrnile 404)`);
    return null;
  }
  if (!odgovor.ok) {
    throw new NapakaStoritve('Projekcije', `Projekcije so vrnile status ${odgovor.status}`);
  }

  const p = (await odgovor.json()) as Partial<Projekcija>;
  if (
    typeof p.zacetek !== 'string' ||
    typeof p.cena !== 'number' ||
    !Number.isInteger(p.dvorana?.vrste) ||
    !Number.isInteger(p.dvorana?.sedezevVVrsti)
  ) {
    throw new NapakaStoritve('Projekcije', 'Nepričakovana oblika odgovora');
  }

  return {
    id: projekcijaId,
    zacetek: p.zacetek,
    cena: p.cena,
    dvorana: { vrste: p.dvorana!.vrste, sedezevVVrsti: p.dvorana!.sedezevVVrsti },
    filmNaslov: typeof p.filmNaslov === 'string' ? p.filmNaslov : undefined,
  };
}