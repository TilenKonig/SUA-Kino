import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

// Klici /api za projekcije, sedeže, nakup in moje vstopnice
@Injectable({ providedIn: 'root' })
export class VstopniceService {
  private readonly http = inject(HttpClient);
}
