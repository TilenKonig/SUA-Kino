import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

// Klici /api/admin/** (brez urejanja filmov, dvoran in projekcij; to je samo v Swaggerju)
@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly http = inject(HttpClient);
}
