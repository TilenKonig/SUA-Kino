import type { FastifyRequest } from 'fastify';
import { glaveZaKlic, zapisiLog } from '../logiranje';
import type { Projekcija } from './projekcije';

const TIMEOUT_MS = 3000;

interface KupljenSedez {
  vrsta: number;
  sedez: number;
}

function opisProjekcije(projekcija: Projekcija): string {
  const cas = new Date(projekcija.zacetek).toLocaleString('sl-SI', {
    timeZone: 'Europe/Ljubljana',
    day: 'numeric',
    month: 'numeric',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
  const naslov = projekcija.filmNaslov ?? `projekcija ${projekcija.id}`;
  return `${naslov}, ${cas}`;
}

export function sporociloNakupa(projekcija: Projekcija, sedezi: KupljenSedez[]): string {
  const seznam = sedezi.map((s) => `vrsta ${s.vrsta}, sedež ${s.sedez}`).join('; ');
  const skupaj = (projekcija.cena * sedezi.length).toFixed(2);
  const uvod = sedezi.length === 1 ? 'Kupljena vstopnica' : `Kupljene vstopnice (${sedezi.length})`;
  return `${uvod}: ${opisProjekcije(projekcija)} – ${seznam}. Skupaj ${skupaj} €.`;
}

export async function posljiObvestilo(
  uporabnikId: number,
  sporocilo: string,
  request: FastifyRequest,
): Promise<void> {
  const url = `${process.env.OBVESTILA_URL}/obvestila`;
  zapisiLog(request, 'INFO', `Klic storitve Obvestila POST ${url} (uporabnik ${uporabnikId})`);

  try {
    const odgovor = await fetch(url, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', ...glaveZaKlic(request) },
      body: JSON.stringify({ uporabnikId, sporocilo }),
      signal: AbortSignal.timeout(TIMEOUT_MS),
    });

    if (!odgovor.ok) {
      zapisiLog(request, 'WARN', `Obvestila so zavrnila obvestilo o nakupu (status ${odgovor.status}, uporabnik ${uporabnikId})`);
    }
  } catch (napaka) {
    const vzrok = napaka instanceof Error ? napaka.message : String(napaka);
    zapisiLog(request, 'WARN', `Obvestila niso dosegljiva, obvestilo o nakupu ni poslano (uporabnik ${uporabnikId}): ${vzrok}`);
  }
}
