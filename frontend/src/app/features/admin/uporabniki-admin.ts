import { Component, inject } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { AdminService } from './admin.service';

@Component({
  selector: 'app-uporabniki-admin',
  imports: [MatTableModule],
  template: `
    <table mat-table [dataSource]="uporabniki.value() ?? []">
      <ng-container matColumnDef="id">
        <th mat-header-cell *matHeaderCellDef>Id</th>
        <td mat-cell *matCellDef="let u">{{ u.id }}</td>
      </ng-container>
      <ng-container matColumnDef="ime">
        <th mat-header-cell *matHeaderCellDef>Ime</th>
        <td mat-cell *matCellDef="let u">{{ u.ime }}</td>
      </ng-container>
      <ng-container matColumnDef="email">
        <th mat-header-cell *matHeaderCellDef>Email</th>
        <td mat-cell *matCellDef="let u">{{ u.email }}</td>
      </ng-container>
      <ng-container matColumnDef="vloga">
        <th mat-header-cell *matHeaderCellDef>Vloga</th>
        <td mat-cell *matCellDef="let u">{{ u.vloga }}</td>
      </ng-container>
      <tr mat-header-row *matHeaderRowDef="stolpci"></tr>
      <tr mat-row *matRowDef="let row; columns: stolpci"></tr>
    </table>
  `,
  styleUrl: './admin.scss',
})
export class UporabnikiAdmin {
  protected readonly uporabniki = inject(AdminService).uporabniki();
  protected readonly stolpci = ['id', 'ime', 'email', 'vloga'];
}
