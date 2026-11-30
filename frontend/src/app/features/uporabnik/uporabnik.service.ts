import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

// Klici /api za profil, geslo in obvestila
@Injectable({ providedIn: 'root' })
export class UporabnikService {
  private readonly http = inject(HttpClient);
}
