import { Projekcija } from '../filmi/filmi.models';

export interface Sedez {
  vrsta: number;
  sedez: number;
}

export interface SedeziProjekcije {
  projekcija: Projekcija;
  zasedeni: Sedez[];
}

export interface Vstopnica {
  id: number;
  projekcijaId: number;
  vrsta: number;
  sedez: number;
  cena: number;
  unovcena: boolean;
  ustvarjeno: string;
}

export interface MojaVstopnica extends Omit<Vstopnica, 'projekcijaId'> {
  projekcija: Projekcija;
}
