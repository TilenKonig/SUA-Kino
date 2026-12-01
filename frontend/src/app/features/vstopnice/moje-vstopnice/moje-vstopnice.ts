import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { VstopniceService } from '../vstopnice.service';

@Component({
  imports: [DatePipe, DecimalPipe, MatTableModule],
  template: `
    <h1>Moje vstopnice</h1>
    @if (vstopnice.value(); as vstopnice) {
      @if (vstopnice.length === 0) {
        <p>Nimaš še nobene vstopnice.</p>
      } @else {
        <table mat-table [dataSource]="vstopnice">
          <ng-container matColumnDef="film">
            <th mat-header-cell *matHeaderCellDef>Film</th>
            <td mat-cell *matCellDef="let v">{{ v.projekcija.filmNaslov }}</td>
          </ng-container>
          <ng-container matColumnDef="zacetek">
            <th mat-header-cell *matHeaderCellDef>Začetek</th>
            <td mat-cell *matCellDef="let v">{{ v.projekcija.zacetek | date: 'd. M. yyyy, HH:mm' }}</td>
          </ng-container>
          <ng-container matColumnDef="dvorana">
            <th mat-header-cell *matHeaderCellDef>Dvorana</th>
            <td mat-cell *matCellDef="let v">{{ v.projekcija.dvorana.ime }}</td>
          </ng-container>
          <ng-container matColumnDef="sedez">
            <th mat-header-cell *matHeaderCellDef>Vrsta / sedež</th>
            <td mat-cell *matCellDef="let v">{{ v.vrsta }} / {{ v.sedez }}</td>
          </ng-container>
          <ng-container matColumnDef="cena">
            <th mat-header-cell *matHeaderCellDef>Cena</th>
            <td mat-cell *matCellDef="let v">{{ v.cena | number: '1.2-2' }} €</td>
          </ng-container>
          <ng-container matColumnDef="unovcena">
            <th mat-header-cell *matHeaderCellDef>Unovčena</th>
            <td mat-cell *matCellDef="let v">{{ v.unovcena ? 'da' : 'ne' }}</td>
          </ng-container>
          <tr mat-header-row *matHeaderRowDef="stolpci"></tr>
          <tr mat-row *matRowDef="let row; columns: stolpci"></tr>
        </table>
      }
    }
  `,
})
export default class MojeVstopnicePage {
  protected readonly vstopnice = inject(VstopniceService).mojeVstopnice();
  protected readonly stolpci = ['film', 'zacetek', 'dvorana', 'sedez', 'cena', 'unovcena'];
}
