import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';

const TOKEN_KEY = 'token';

export interface LoggedInUser { id: number; ime: string; vloga: string; }
export interface Prijava { zeton: string; potece: string; }
export interface Uporabnik { id: number; ime: string; email: string; vloga: string; }

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  readonly token = signal(localStorage.getItem(TOKEN_KEY));
  readonly user = computed(() => decodeToken(this.token()));
  readonly isLoggedIn = computed(() => this.user() !== null);
  readonly isAdmin = computed(() => this.user()?.vloga === 'admin');

  prijava(email: string, geslo: string): Observable<Prijava> {
    return this.http
      .post<Prijava>('/api/avtentikacija/prijava', { email, geslo })
      .pipe(tap(odgovor => this.saveToken(odgovor.zeton)));
  }

  registracija(ime: string, email: string, geslo: string): Observable<Uporabnik> {
    return this.http.post<Uporabnik>('/api/avtentikacija/registracija', { ime, email, geslo });
  }

  saveToken(token: string) {
    localStorage.setItem(TOKEN_KEY, token);
    this.token.set(token);
  }

  logout() {
    localStorage.removeItem(TOKEN_KEY);
    this.token.set(null);
    this.router.navigate(['/prijava']);
  }
}

// Reads JWT claims (sub, name, vloga, exp) without a library; expired or broken token = logged out
function decodeToken(token: string | null): LoggedInUser | null {
  if (!token) {
    return null;
  }
  try {
    const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    const bytes = Uint8Array.from(atob(base64), char => char.charCodeAt(0));
    const claims = JSON.parse(new TextDecoder().decode(bytes));
    if (claims.exp * 1000 < Date.now()) {
      return null;
    }
    return { id: Number(claims.sub), ime: claims.name, vloga: claims.vloga };
  } catch {
    return null;
  }
}
