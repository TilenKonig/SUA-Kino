import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, input, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { Router } from '@angular/router';
import { Sedez } from '../vstopnice.models';
import { VstopniceService } from '../vstopnice.service';

const MAX_SEDEZEV = 10;  // omejitev storitve Vstopnice na en nakup

@Component({
  imports: [DatePipe, DecimalPipe, MatButtonModule],
  templateUrl: './nakup.html',
  styleUrl: './nakup.scss',
})
export default class NakupPage {
  private readonly vstopniceService = inject(VstopniceService);
  private readonly router = inject(Router);

  readonly id = input.required<string>();  // :id projekcije iz poti
  protected readonly sedezi = this.vstopniceService.sedezi(this.id);
  protected readonly izbrani = signal<Sedez[]>([]);

  protected readonly vrste = computed(() => stevilke(this.sedezi.value()?.projekcija.dvorana.vrste ?? 0));
  protected readonly sedeziVVrsti = computed(() => stevilke(this.sedezi.value()?.projekcija.dvorana.sedezevVVrsti ?? 0));
  protected readonly cena = computed(() => this.izbrani().length * (this.sedezi.value()?.projekcija.cena ?? 0));

  protected jeZaseden(vrsta: number, sedez: number): boolean {
    return vsebuje(this.sedezi.value()?.zasedeni ?? [], vrsta, sedez);
  }

  protected jeIzbran(vrsta: number, sedez: number): boolean {
    return vsebuje(this.izbrani(), vrsta, sedez);
  }

  protected preklopi(vrsta: number, sedez: number) {
    if (this.jeIzbran(vrsta, sedez)) {
      this.izbrani.update(izbrani => izbrani.filter(s => s.vrsta !== vrsta || s.sedez !== sedez));
    } else if (this.izbrani().length < MAX_SEDEZEV) {
      this.izbrani.update(izbrani => [...izbrani, { vrsta, sedez }]);
    }
  }

  protected kupi() {
    this.vstopniceService.kupi(Number(this.id()), this.izbrani())
      .subscribe(() => this.router.navigate(['/moje-vstopnice']));
  }
}

// [1, 2, ..., n]
function stevilke(n: number): number[] {
  return Array.from({ length: n }, (_, i) => i + 1);
}

function vsebuje(sedezi: Sedez[], vrsta: number, sedez: number): boolean {
  return sedezi.some(s => s.vrsta === vrsta && s.sedez === sedez);
}
