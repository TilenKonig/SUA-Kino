import { Component } from '@angular/core';
import { MatTabsModule } from '@angular/material/tabs';
import { DvoraneAdmin } from './dvorane-admin';
import { FilmiAdmin } from './filmi-admin';
import { OceneAdmin } from './ocene-admin';
import { ProjekcijeAdmin } from './projekcije-admin';
import { UporabnikiAdmin } from './uporabniki-admin';

// matTabContent: zavihek se ustvari (in naloži podatke) šele, ko ga odpreš
@Component({
  imports: [MatTabsModule, FilmiAdmin, DvoraneAdmin, ProjekcijeAdmin, OceneAdmin, UporabnikiAdmin],
  template: `
    <h1>Admin</h1>
    <mat-tab-group>
      <mat-tab label="Filmi"><ng-template matTabContent><app-filmi-admin /></ng-template></mat-tab>
      <mat-tab label="Dvorane"><ng-template matTabContent><app-dvorane-admin /></ng-template></mat-tab>
      <mat-tab label="Projekcije"><ng-template matTabContent><app-projekcije-admin /></ng-template></mat-tab>
      <mat-tab label="Ocene"><ng-template matTabContent><app-ocene-admin /></ng-template></mat-tab>
      <mat-tab label="Uporabniki"><ng-template matTabContent><app-uporabniki-admin /></ng-template></mat-tab>
    </mat-tab-group>
  `,
})
export default class AdminPage {}
