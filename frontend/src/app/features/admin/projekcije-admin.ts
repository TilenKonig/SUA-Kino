import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { FilmiService } from '../filmi/filmi.service';
import { VstopniceService } from '../vstopnice/vstopnice.service';
import { AdminService } from './admin.service';

@Component({
  selector: 'app-projekcije-admin',
  imports: [
    DatePipe, DecimalPipe, ReactiveFormsModule,
    MatButtonModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatTableModule,
  ],
  templateUrl: './projekcije-admin.html',
  styleUrl: './admin.scss',
})
export class ProjekcijeAdmin {
  private readonly adminService = inject(AdminService);

  protected readonly projekcije = inject(VstopniceService).projekcije();
  protected readonly filmi = inject(FilmiService).filmi();
  protected readonly dvorane = this.adminService.dvorane();

  protected readonly form = inject(FormBuilder).group({
    filmId: [null as number | null, Validators.required],
    dvoranaId: [null as number | null, Validators.required],
    zacetek: ['', Validators.required],
    cena: [7, [Validators.required, Validators.min(0)]],
  });

  protected dodaj() {
    const { filmId, dvoranaId, zacetek, cena } = this.form.getRawValue();
    // datetime-local je v lokalnem času, API pričakuje ISO v UTC
    const projekcija = { filmId: filmId!, dvoranaId: dvoranaId!, zacetek: new Date(zacetek!).toISOString(), cena: cena! };
    this.adminService.ustvariProjekcijo(projekcija).subscribe(() => {
      this.form.reset({ cena: 7 });
      this.projekcije.reload();
    });
  }

  protected izbrisi(id: number) {
    this.adminService.izbrisiProjekcijo(id).subscribe(() => this.projekcije.reload());
  }
}
