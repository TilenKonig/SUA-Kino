import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, effect, inject, input } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatSelectModule } from '@angular/material/select';
import { RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { FilmiService } from '../filmi.service';

@Component({
  imports: [
    RouterLink, DatePipe, DecimalPipe, ReactiveFormsModule,
    MatButtonModule, MatChipsModule, MatFormFieldModule, MatInputModule, MatListModule, MatSelectModule,
  ],
  templateUrl: './film.html',
  styleUrl: './film.scss',
})
export default class FilmPage {
  private readonly filmiService = inject(FilmiService);

  readonly id = input.required<string>();  // :id iz poti
  protected readonly film = this.filmiService.film(this.id);
  protected readonly mojaOcena = computed(() => this.film.value()?.ocene.find(ocena => ocena.mojaOcena));

  protected readonly form = inject(FormBuilder).nonNullable.group({
    ocena: [5, Validators.required],
    komentar: ['', Validators.maxLength(2000)],
  });

  constructor() {
    // obrazec napolni z mojo oceno, ko se film naloži
    effect(() => {
      const moja = this.mojaOcena();
      this.form.setValue({ ocena: moja?.ocena ?? 5, komentar: moja?.komentar ?? '' });
    });
  }

  protected shraniOceno() {
    const { ocena, komentar } = this.form.getRawValue();
    const moja = this.mojaOcena();
    if (moja) {
      this.reloadAfter(this.filmiService.posodobiOceno(moja.id, ocena, komentar));
    } else {
      this.reloadAfter(this.filmiService.dodajOceno(Number(this.id()), ocena, komentar));
    }
  }

  protected izbrisiOceno(id: number) {
    this.reloadAfter(this.filmiService.izbrisiOceno(id));
  }

  protected dodajNaSeznam() {
    this.reloadAfter(this.filmiService.dodajNaSeznam(Number(this.id())));
  }

  protected odstraniSSeznama(id: number) {
    this.reloadAfter(this.filmiService.odstraniSSeznama(id));
  }

  private reloadAfter(request: Observable<unknown>) {
    request.subscribe(() => this.film.reload());
  }
}
