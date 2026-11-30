import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

// Klici /api za filme, žanre, ocene in seznam ogledov
@Injectable({ providedIn: 'root' })
export class FilmiService {
  private readonly http = inject(HttpClient);
}
