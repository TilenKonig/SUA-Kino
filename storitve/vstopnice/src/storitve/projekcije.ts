import { NapakaStoritve } from '../napake';

export interface Projekcija {
  id: number;
  zacetek: string;
  cena: number;
  dvorana: { vrste: number; sedezevVVrsti: number };
  filmNaslov?: string;
}

const TIMEOUT_MS = 3000;

export async function pridobiProjekcijo(projekcijaId: number, authorization?: string): Promise<Projekcija | null> {
  let odgovor: Response;
  try {
    odgovor = await fetch(`${process.env.PROJEKCIJE_URL}/projekcije/${projekcijaId}`, {
      headers: authorization ? { Authorization: authorization } : {},
      signal: AbortSignal.timeout(TIMEOUT_MS),
    });
  } catch (napaka) {
    throw new NapakaStoritve('Projekcije', napaka);
  }

  if (odgovor.status === 404) return null;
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