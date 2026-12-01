import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Uporabnik } from '../../core/auth/auth.service';

export interface Obvestilo {
  id: number;
  sporocilo: string;
  ustvarjeno: string;
  prebrano: boolean;
}

// Klici /api za profil, geslo in obvestila
@Injectable({ providedIn: 'root' })
export class UporabnikService {
  private readonly http = inject(HttpClient);

  profil() {
    return httpResource<Uporabnik>(() => '/api/profil');
  }

  posodobiProfil(ime: string, email: string) {
    return this.http.put<Uporabnik>('/api/profil', { ime, email });
  }

  spremeniGeslo(staroGeslo: string, novoGeslo: string) {
    return this.http.put<void>('/api/profil/geslo', { staroGeslo, novoGeslo });
  }

  obvestila() {
    return httpResource<Obvestilo[]>(() => '/api/obvestila');
  }

  oznaciPrebrano(id: number) {
    return this.http.put<Obvestilo>(`/api/obvestila/${id}/prebrano`, null);
  }

  izbrisiObvestilo(id: number) {
    return this.http.delete<void>(`/api/obvestila/${id}`);
  }
}
