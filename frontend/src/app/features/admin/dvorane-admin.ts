import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTableModule } from '@angular/material/table';
import { AdminService } from './admin.service';

@Component({
  selector: 'app-dvorane-admin',
  imports: [ReactiveFormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatTableModule],
  template: `
    <form [formGroup]="form" (ngSubmit)="dodaj()">
      <mat-form-field>
        <mat-label>Ime</mat-label>
        <input matInput formControlName="ime" />
      </mat-form-field>
      <mat-form-field>
        <mat-label>Vrste</mat-label>
        <input matInput type="number" min="1" max="100" formControlName="vrste" />
      </mat-form-field>
      <mat-form-field>
        <mat-label>Sedežev v vrsti</mat-label>
        <input matInput type="number" min="1" max="100" formControlName="sedezevVVrsti" />
      </mat-form-field>
      <button mat-flat-button type="submit" [disabled]="form.invalid">Dodaj dvorano</button>
    </form>

    <table mat-table [dataSource]="dvorane.value() ?? []">
      <ng-container matColumnDef="ime">
        <th mat-header-cell *matHeaderCellDef>Ime</th>
        <td mat-cell *matCellDef="let dvorana">{{ dvorana.ime }}</td>
      </ng-container>
      <ng-container matColumnDef="velikost">
        <th mat-header-cell *matHeaderCellDef>Vrste × sedeži</th>
        <td mat-cell *matCellDef="let dvorana">{{ dvorana.vrste }} × {{ dvorana.sedezevVVrsti }}</td>
      </ng-container>
      <ng-container matColumnDef="akcije">
        <th mat-header-cell *matHeaderCellDef></th>
        <td mat-cell *matCellDef="let dvorana"><button mat-button (click)="izbrisi(dvorana.id)">Izbriši</button></td>
      </ng-container>
      <tr mat-header-row *matHeaderRowDef="['ime', 'velikost', 'akcije']"></tr>
      <tr mat-row *matRowDef="let row; columns: ['ime', 'velikost', 'akcije']"></tr>
    </table>
  `,
  styleUrl: './admin.scss',
})
export class DvoraneAdmin {
  private readonly adminService = inject(AdminService);
  protected readonly dvorane = this.adminService.dvorane();

  // vrste in sedeži 1–100 kot v storitvi Vstopnice
  protected readonly form = inject(FormBuilder).nonNullable.group({
    ime: ['', Validators.required],
    vrste: [8, [Validators.required, Validators.min(1), Validators.max(100)]],
    sedezevVVrsti: [10, [Validators.required, Validators.min(1), Validators.max(100)]],
  });

  protected dodaj() {
    this.adminService.ustvariDvorano(this.form.getRawValue()).subscribe(() => {
      this.form.reset();
      this.dvorane.reload();
    });
  }

  protected izbrisi(id: number) {
    this.adminService.izbrisiDvorano(id).subscribe(() => this.dvorane.reload());
  }
}
