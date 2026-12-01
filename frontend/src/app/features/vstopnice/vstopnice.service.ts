import { HttpClient, httpResource } from '@angular/common/http';
import { Injectable, Signal, inject } from '@angular/core';
import { MojaVstopnica, Sedez, SedeziProjekcije, Vstopnica } from './vstopnice.models';

// Klici /api za sedeže projekcije, nakup in moje vstopnice
@Injectable({ providedIn: 'root' })
export class VstopniceService {
  private readonly http = inject(HttpClient);

  sedezi(projekcijaId: Signal<string>) {
    return httpResource<SedeziProjekcije>(() => `/api/projekcije/${projekcijaId()}/sedezi`);
  }

  kupi(projekcijaId: number, sedezi: Sedez[]) {
    return this.http.post<Vstopnica[]>('/api/vstopnice', { projekcijaId, sedezi });
  }

  mojeVstopnice() {
    return httpResource<MojaVstopnica[]>(() => '/api/moje-vstopnice');
  }
}
