import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const authService = inject(AuthService);

  // Leer cookie XSRF-TOKEN si existe
  const xsrfToken = document.cookie
    .split('; ')
    .find(row => row.startsWith('XSRF-TOKEN='))
    ?.split('=')[1];

  let headers = req.headers;
  if (xsrfToken && req.method !== 'GET') {
    headers = headers.set('X-XSRF-TOKEN', decodeURIComponent(xsrfToken));
  }

  // Clonar petición incluyendo cookies (withCredentials)
  const clonedReq = req.clone({
    withCredentials: true,
    headers
  });

  return next(clonedReq).pipe(
    catchError((error: HttpErrorResponse) => {
      // Si el backend devuelve 401 (sesión expirada o no autenticado)
      if (error.status === 401 && !req.url.includes('/auth/login')) {
        authService.clearLocalState();
        router.navigate(['/login'], { queryParams: { expired: 'true' } });
      }
      return throwError(() => error);
    })
  );
};
