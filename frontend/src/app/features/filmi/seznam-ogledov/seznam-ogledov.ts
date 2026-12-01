import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { RouterLink } from '@angular/router';
import { FilmiService } from '../filmi.service';

@Component({
  imports: [RouterLink, MatButtonModule, MatListModule],
  template: `
    <h1>Seznam ogledov</h1>
    <mat-list>
      @for (vnos of seznam.value(); track vnos.id) {
        <mat-list-item>
          <a matListItemTitle [routerLink]="['/filmi', vnos.filmId]">{{ vnos.naslov }}</a>
          <button matListItemMeta mat-button (click)="odstrani(vnos.id)">Odstrani</button>
        </mat-list-item>
      } @empty {
        @if (!seznam.isLoading()) {
          <p>Seznam je prazen.</p>
        }
      }
    </mat-list>
  `,
})
export default class SeznamOgledovPage {
  private readonly filmiService = inject(FilmiService);
  protected readonly seznam = this.filmiService.seznamOgledov();

  protected odstrani(id: number) {
    this.filmiService.odstraniSSeznama(id).subscribe(() => this.seznam.reload());
  }
}
