import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';

@Component({
  imports: [ReactiveFormsModule, RouterLink, MatCardModule, MatFormFieldModule, MatInputModule, MatButtonModule],
  templateUrl: './registracija.html',
  styleUrl: '../auth.scss',
})
export default class RegistracijaPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly snackBar = inject(MatSnackBar);

  // pravila kot v storitvi Uporabniki (geslo 8–128 znakov)
  protected readonly form = inject(FormBuilder).nonNullable.group({
    ime: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    geslo: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(128)]],
  });

  protected submit() {
    const { ime, email, geslo } = this.form.getRawValue();
    this.auth.registracija(ime, email, geslo).subscribe(() => {
      this.snackBar.open('Registracija uspela, zdaj se prijavi.', 'Zapri', { duration: 5000 });
      this.router.navigate(['/prijava']);
    });
  }
}
