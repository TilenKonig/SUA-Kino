import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatListModule } from '@angular/material/list';
import { MatSelectModule } from '@angular/material/select';
import { Observable } from 'rxjs';
import { FilmiService } from '../filmi/filmi.service';
import { AdminService } from './admin.service';

// shortcut: skrite ocene Ocene ne vračajo, zato jih tu ni mogoče ponovno prikazati; za to bi rabili GET /admin/ocene
@Component({
  selector: 'app-ocene-admin',
  imports: [MatButtonModule, MatFormFieldModule, MatListModule, MatSelectModule],
  template: `
    <mat-form-field>
      <mat-label>Film</mat-label>
      <mat-select [value]="filmId()" (valueChange)="filmId.set($event)">
        @for (film of filmi.value(); track film.id) {
          <mat-option [value]="'' + film.id">{{ film.naslov }}</mat-option>
        }
      </mat-select>
    </mat-form-field>

    <mat-list>
      @for (ocena of film.value()?.ocene; track ocena.id) {
        <mat-list-item>
          <span matListItemTitle>{{ ocena.ocena }} ★ · uporabnik {{ ocena.uporabnikId }}</span>
          <span matListItemLine>{{ ocena.komentar }}</span>
          <span matListItemMeta>
            <button mat-button (click)="skrij(ocena.id)">Skrij</button>
            <button mat-button (click)="izbrisi(ocena.id)">Izbriši</button>
          </span>
        </mat-list-item>
      } @empty {
        @if (film.value()) {
          <p>Film nima vidnih ocen.</p>
        }
      }
    </mat-list>
  `,
  styleUrl: './admin.scss',
})
export class OceneAdmin {
  private readonly adminService = inject(AdminService);
  private readonly filmiService = inject(FilmiService);

  protected readonly filmId = signal<string | undefined>(undefined);
  protected readonly filmi = this.filmiService.filmi();
  protected readonly film = this.filmiService.film(this.filmId);

  protected skrij(id: number) {
    this.reloadAfter(this.adminService.skrijOceno(id));
  }

  protected izbrisi(id: number) {
    this.reloadAfter(this.adminService.izbrisiOceno(id));
  }

  private reloadAfter(request: Observable<unknown>) {
    request.subscribe(() => this.film.reload());
  }
}
