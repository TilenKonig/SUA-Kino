import { DatePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { UporabnikService } from '../uporabnik.service';

@Component({
  imports: [DatePipe, MatButtonModule, MatListModule],
  template: `
    <h1>Obvestila</h1>
    <mat-list>
      @for (obvestilo of obvestila.value(); track obvestilo.id) {
        <mat-list-item>
          <span matListItemTitle [class.neprebrano]="!obvestilo.prebrano">{{ obvestilo.sporocilo }}</span>
          <span matListItemLine>{{ obvestilo.ustvarjeno | date: 'd. M. yyyy, HH:mm' }}</span>
          <span matListItemMeta>
            @if (!obvestilo.prebrano) {
              <button mat-button (click)="oznaciPrebrano(obvestilo.id)">Označi prebrano</button>
            }
            <button mat-button (click)="izbrisi(obvestilo.id)">Izbriši</button>
          </span>
        </mat-list-item>
      } @empty {
        @if (!obvestila.isLoading()) {
          <p>Ni obvestil.</p>
        }
      }
    </mat-list>
  `,
  styles: `.neprebrano { font-weight: bold; }`,
})
export default class ObvestilaPage {
  private readonly uporabnikService = inject(UporabnikService);
  protected readonly obvestila = this.uporabnikService.obvestila();

  protected oznaciPrebrano(id: number) {
    this.uporabnikService.oznaciPrebrano(id).subscribe(() => this.obvestila.reload());
  }

  protected izbrisi(id: number) {
    this.uporabnikService.izbrisiObvestilo(id).subscribe(() => this.obvestila.reload());
  }
}
