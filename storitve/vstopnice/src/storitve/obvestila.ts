import type { FastifyBaseLogger } from 'fastify';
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
  authorization: string | undefined,
  log: FastifyBaseLogger,
): Promise<void> {
  try {
    const odgovor = await fetch(`${process.env.OBVESTILA_URL}/obvestila`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        ...(authorization ? { Authorization: authorization } : {}),
      },
      body: JSON.stringify({ uporabnikId, sporocilo }),
      signal: AbortSignal.timeout(TIMEOUT_MS),
    });

    if (!odgovor.ok) {
      log.warn({ status: odgovor.status, uporabnikId }, 'Obvestila so zavrnila obvestilo o nakupu');
    }
  } catch (napaka) {
    log.warn({ err: napaka, uporabnikId }, 'Obvestila niso dosegljiva, obvestilo o nakupu ni poslano');
  }
}
