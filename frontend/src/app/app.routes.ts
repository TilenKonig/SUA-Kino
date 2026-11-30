import { Routes } from '@angular/router';
import { adminGuard, authGuard } from './core/auth/auth.guards';

export const routes: Routes = [
  { path: 'prijava', loadComponent: () => import('./features/auth/prijava/prijava') },
  { path: 'registracija', loadComponent: () => import('./features/auth/registracija/registracija') },
  {
    path: '',
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'filmi' },
      { path: 'filmi', loadComponent: () => import('./features/filmi/filmi/filmi') },
      { path: 'filmi/:id', loadComponent: () => import('./features/filmi/film/film') },
      { path: 'seznam-ogledov', loadComponent: () => import('./features/filmi/seznam-ogledov/seznam-ogledov') },
      { path: 'projekcije/:id/nakup', loadComponent: () => import('./features/vstopnice/nakup/nakup') },
      { path: 'moje-vstopnice', loadComponent: () => import('./features/vstopnice/moje-vstopnice/moje-vstopnice') },
      { path: 'obvestila', loadComponent: () => import('./features/uporabnik/obvestila/obvestila') },
      { path: 'profil', loadComponent: () => import('./features/uporabnik/profil/profil') },
      { path: 'admin', canActivate: [adminGuard], loadComponent: () => import('./features/admin/admin') },
    ],
  },
  { path: '**', redirectTo: '' },
];
