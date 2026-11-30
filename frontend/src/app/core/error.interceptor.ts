import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { catchError, throwError } from 'rxjs';
import { AuthService } from './auth/auth.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const snackBar = inject(MatSnackBar);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && !req.url.startsWith('/api/avtentikacija')) {
        auth.logout();
      }
      snackBar.open(errorMessage(error), 'Zapri', { duration: 5000 });
      return throwError(() => error);
    }),
  );
};

// {napaka, sporocilo} iz naših storitev ali {title} iz C# storitev (ProblemDetails)
function errorMessage(error: HttpErrorResponse): string {
  const body = error.error;
  return body?.sporocilo ?? body?.title ?? body?.napaka ?? 'Strežnik ni dosegljiv.';
}
