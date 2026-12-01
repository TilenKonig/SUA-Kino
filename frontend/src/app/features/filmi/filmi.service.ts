import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, Signal, inject } from '@angular/core';
import { FilmKartica, FilmPodrobnosti, Ocena, SeznamOgledovVnos } from './filmi.models';

// Klici /api za filme, ocene in seznam ogledov.
// GET-i so httpResource (signal z value(), isLoading(), reload()), klicati jih je treba ob ustvarjanju komponente.
@Injectable({ providedIn: 'root' })
export class FilmiService {
  private readonly http = inject(HttpClient);

  filmi() {
    return httpResource<FilmKartica[]>(() => '/api/filmi');
  }

  film(id: Signal<string>) {
    return httpResource<FilmPodrobnosti>(() => `/api/filmi/${id()}`);
  }

  dodajOceno(filmId: number, ocena: number, komentar: string) {
    return this.http.post<Ocena>('/api/ocene', { filmId, ocena, komentar });
  }

  posodobiOceno(id: number, ocena: number, komentar: string) {
    return this.http.put<Ocena>(`/api/ocene/${id}`, { ocena, komentar });
  }

  izbrisiOceno(id: number) {
    return this.http.delete<void>(`/api/ocene/${id}`);
  }

  seznamOgledov() {
    return httpResource<SeznamOgledovVnos[]>(() => '/api/seznam-ogledov');
  }

  dodajNaSeznam(filmId: number) {
    return this.http.post<SeznamOgledovVnos>('/api/seznam-ogledov', { filmId });
  }

  odstraniSSeznama(id: number) {
    return this.http.delete<void>(`/api/seznam-ogledov/${id}`);
  }
}
