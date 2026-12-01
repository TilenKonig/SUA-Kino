import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Uporabnik } from '../../core/auth/auth.service';
import { Dvorana } from '../filmi/filmi.models';

export interface NovFilm {
  naslov: string;
  opis: string;
  trajanjeMinut: number;
  zanrIds: number[];
}

export interface NovaProjekcija {
  filmId: number;
  dvoranaId: number;
  zacetek: string;
  cena: number;
}

// Klici /api/admin/** (brez urejanja filmov, dvoran in projekcij; to je samo v Swaggerju)
@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly http = inject(HttpClient);

  uporabniki() {
    return httpResource<Uporabnik[]>(() => '/api/admin/uporabniki');
  }

  ustvariFilm(film: NovFilm) {
    return this.http.post('/api/admin/filmi', film);
  }

  izbrisiFilm(id: number) {
    return this.http.delete<void>(`/api/admin/filmi/${id}`);
  }

  ustvariZanr(ime: string) {
    return this.http.post('/api/admin/zanri', { ime });
  }

  izbrisiZanr(id: number) {
    return this.http.delete<void>(`/api/admin/zanri/${id}`);
  }

  dvorane() {
    return httpResource<Dvorana[]>(() => '/api/admin/dvorane');
  }

  ustvariDvorano(dvorana: Omit<Dvorana, 'id'>) {
    return this.http.post<Dvorana>('/api/admin/dvorane', dvorana);
  }

  izbrisiDvorano(id: number) {
    return this.http.delete<void>(`/api/admin/dvorane/${id}`);
  }

  ustvariProjekcijo(projekcija: NovaProjekcija) {
    return this.http.post('/api/admin/projekcije', projekcija);
  }

  izbrisiProjekcijo(id: number) {
    return this.http.delete<void>(`/api/admin/projekcije/${id}`);
  }

  skrijOceno(id: number) {
    return this.http.put(`/api/admin/ocene/${id}/skrita`, { skrita: true });
  }

  izbrisiOceno(id: number) {
    return this.http.delete<void>(`/api/admin/ocene/${id}`);
  }
}
