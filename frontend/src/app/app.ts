import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatToolbarModule } from '@angular/material/toolbar';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth/auth.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, MatToolbarModule, MatButtonModule],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  protected readonly auth = inject(AuthService);

  protected readonly links = [
    { path: '/filmi', label: 'Filmi' },
    { path: '/moje-vstopnice', label: 'Moje vstopnice' },
    { path: '/seznam-ogledov', label: 'Seznam ogledov' },
    { path: '/obvestila', label: 'Obvestila' },
    { path: '/profil', label: 'Profil' },
  ];
}
