
export interface Projekcija {
  id: number;
  zacetek: string;
  cena: number;
  dvorana: { vrste: number; sedezevVVrsti: number };
}

export async function pridobiProjekcijo(projekcijaId: number, authorization?: string): Promise<Projekcija | null> {
  void authorization;
  return {
    id: projekcijaId,
    zacetek: new Date(Date.now() + 24 * 60 * 60 * 1000).toISOString(),
    cena: 7.5,
    dvorana: { vrste: 10, sedezevVVrsti: 15 },
  };
}