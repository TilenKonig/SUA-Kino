// Oblike odgovorov Frontend API-ja (dto/filmi, dto/projekcije)

export interface Zanr {
  id: number;
  ime: string;
}

export interface FilmKartica {
  id: number;
  naslov: string;
  trajanjeMinut: number;
  zanri: string[];
  povprecnaOcena: number | null;
  steviloOcen: number;
}

export interface FilmPodrobnosti extends FilmKartica {
  opis: string;
  ocene: Ocena[];
  projekcije: Projekcija[];
  seznamOgledovId: number | null;
}

export interface Ocena {
  id: number;
  filmId: number;
  uporabnikId: number;
  ocena: number;
  komentar: string | null;
  ustvarjena: string;
  mojaOcena: boolean;
}

export interface Dvorana {
  id: number;
  ime: string;
  vrste: number;
  sedezevVVrsti: number;
}

export interface Projekcija {
  id: number;
  filmId: number;
  filmNaslov: string;
  zacetek: string;
  konec: string;
  cena: number;
  dvorana: Dvorana;
}

export interface SeznamOgledovVnos {
  id: number;
  filmId: number;
  naslov: string;
}
