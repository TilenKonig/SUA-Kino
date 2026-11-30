import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

const TOKEN_KEY = 'token';

export interface LoggedInUser { id: number; ime: string; vloga: string; }

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly router = inject(Router);

  readonly token = signal(localStorage.getItem(TOKEN_KEY));
  readonly user = computed(() => decodeToken(this.token()));
  readonly isLoggedIn = computed(() => this.user() !== null);
  readonly isAdmin = computed(() => this.user()?.vloga === 'admin');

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
