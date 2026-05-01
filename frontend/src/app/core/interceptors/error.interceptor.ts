import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { SnackbarService } from '@shared/services/snackbar.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const snackbar = inject(SnackbarService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let errorMessage = 'An error occurred';

      if (error.error instanceof ErrorEvent) {
        errorMessage = `Error: ${error.error.message}`;
      } else {
        if (error.status === 0) {
          errorMessage = 'Unable to connect to the server. Please check if the API is running.';
        } else if (error.status === 401) {
          router.navigate(['/auth/login']);
          errorMessage = 'Unauthorized. Please login again.';
        } else if (error.status === 403) {
          errorMessage = 'Access forbidden';
        } else if (error.status === 404) {
          errorMessage = 'Resource not found';
        } else if (error.error?.error) {
          // Handle new backend error format { error: "message" }
          errorMessage = error.error.error;
        } else if (error.error?.errors) {
          const errors = error.error.errors;
          if (typeof errors === 'object') {
            errorMessage = Object.values(errors).flat().join(', ');
          } else {
            errorMessage = errors;
          }
        } else if (error.error?.message) {
          errorMessage = error.error.message;
        } else {
          errorMessage = error.message;
        }
      }

      console.error('HTTP Error:', errorMessage);
      snackbar.error(errorMessage);
      return throwError(() => new Error(errorMessage));
    })
  );
};
