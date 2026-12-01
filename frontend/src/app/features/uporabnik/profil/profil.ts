import { Component, effect, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar } from '@angular/material/snack-bar';
import { UporabnikService } from '../uporabnik.service';

@Component({
  imports: [ReactiveFormsModule, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule],
  templateUrl: './profil.html',
  styleUrl: './profil.scss',
})
export default class ProfilPage {
  private readonly uporabnikService = inject(UporabnikService);
  private readonly snackBar = inject(MatSnackBar);
  private readonly fb = inject(FormBuilder).nonNullable;

  protected readonly profil = this.uporabnikService.profil();

  protected readonly profilForm = this.fb.group({
    ime: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
  });

  // pravila kot v storitvi Uporabniki (geslo 8–128 znakov)
  protected readonly gesloForm = this.fb.group({
    staroGeslo: ['', Validators.required],
    novoGeslo: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(128)]],
  });

  constructor() {
    // obrazec napolni s podatki profila, ko se naložijo
    effect(() => {
      const profil = this.profil.value();
      if (profil) {
        this.profilForm.setValue({ ime: profil.ime, email: profil.email });
      }
    });
  }

  protected shraniProfil() {
    const { ime, email } = this.profilForm.getRawValue();
    this.uporabnikService.posodobiProfil(ime, email).subscribe(() => {
      // ime v orodni vrstici je iz žetona, zato se spremeni šele po novi prijavi
      this.snackBar.open('Profil shranjen. Novo ime se v orodni vrstici pokaže po ponovni prijavi.', 'Zapri', { duration: 5000 });
      this.profil.reload();
    });
  }

  protected spremeniGeslo() {
    const { staroGeslo, novoGeslo } = this.gesloForm.getRawValue();
    this.uporabnikService.spremeniGeslo(staroGeslo, novoGeslo).subscribe(() => {
      this.snackBar.open('Geslo spremenjeno.', 'Zapri', { duration: 5000 });
      this.gesloForm.reset();
    });
  }
}
