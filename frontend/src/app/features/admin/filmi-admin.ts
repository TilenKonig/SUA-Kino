import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { Observable } from 'rxjs';
import { FilmiService } from '../filmi/filmi.service';
import { AdminService } from './admin.service';

@Component({
  selector: 'app-filmi-admin',
  imports: [ReactiveFormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatTableModule],
  templateUrl: './filmi-admin.html',
  styleUrl: './admin.scss',
})
export class FilmiAdmin {
  private readonly adminService = inject(AdminService);
  private readonly filmiService = inject(FilmiService);
  private readonly fb = inject(FormBuilder).nonNullable;

  protected readonly filmi = this.filmiService.filmi();
  protected readonly zanri = this.filmiService.zanri();

  protected readonly filmForm = this.fb.group({
    naslov: ['', Validators.required],
    opis: [''],
    trajanjeMinut: [90, [Validators.required, Validators.min(1)]],
    zanrIds: [[] as number[]],
  });
  protected readonly zanrForm = this.fb.group({ ime: ['', Validators.required] });

  protected dodajFilm() {
    this.adminService.ustvariFilm(this.filmForm.getRawValue()).subscribe(() => {
      this.filmForm.reset();
      this.filmi.reload();
    });
  }

  protected izbrisiFilm(id: number) {
    this.reloadAfter(this.adminService.izbrisiFilm(id));
  }

  protected dodajZanr() {
    this.adminService.ustvariZanr(this.zanrForm.getRawValue().ime).subscribe(() => {
      this.zanrForm.reset();
      this.zanri.reload();
    });
  }

  protected izbrisiZanr(id: number) {
    this.reloadAfter(this.adminService.izbrisiZanr(id));
  }

  private reloadAfter(request: Observable<unknown>) {
    request.subscribe(() => {
      this.filmi.reload();
      this.zanri.reload();
    });
  }
}
