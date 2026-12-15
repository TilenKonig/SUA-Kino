import type { FastifyRequest } from 'fastify';
import { NapakaStoritve } from '../napake';
import { glaveZaKlic, zapisiLog } from '../logiranje';

export interface Film {
  id: number;
  naslov: string;
  trajanjeMinut: number;
}

const TIMEOUT_MS = 3000;

export async function pridobiFilm(filmId: number, request: FastifyRequest): Promise<Film | null> {
  const url = `${process.env.FILMI_URL}/filmi/${filmId}`;
  zapisiLog(request, 'INFO', `Klic storitve Filmi GET ${url}`);

  let odgovor: Response;
  try {
    odgovor = await fetch(url, {
      headers: glaveZaKlic(request),
      signal: AbortSignal.timeout(TIMEOUT_MS),
    });
  } catch (napaka) {
    throw new NapakaStoritve('Filmi', napaka);
  }

  if (odgovor.status === 404) {
    zapisiLog(request, 'WARN', `Film ${filmId} ne obstaja (Filmi so vrnili 404)`);
    return null;
  }
  if (!odgovor.ok) {
    throw new NapakaStoritve('Filmi', `Filmi so vrnili status ${odgovor.status}`);
  }

  const film = (await odgovor.json()) as Partial<Film>;
  if (typeof film.naslov !== 'string' || !Number.isInteger(film.trajanjeMinut)) {
    throw new NapakaStoritve('Filmi', 'Nepričakovana oblika odgovora');
  }

  return { id: filmId, naslov: film.naslov, trajanjeMinut: film.trajanjeMinut as number };
}
