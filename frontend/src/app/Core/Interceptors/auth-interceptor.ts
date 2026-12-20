import { HttpErrorResponse, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Auth } from '../Services/auth';

// These calls carry their own credentials, so they never get a token.
const AUTH_ENDPOINTS = /\/auth\/(login|register|refresh|logout)$/;

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(Auth);
  const router = inject(Router);

  const isApiCall = request.url.startsWith(environment.apiUrl);
  if (!isApiCall || AUTH_ENDPOINTS.test(request.url)) return next(request);

  const session = auth.snapshot();

  return next(withToken(request, session?.token)).pipe(
    catchError((error: unknown) => {
      const isExpired = error instanceof HttpErrorResponse && error.status === 401 && !!session;
      if (!isExpired) return throwError(() => error);

      // The token probably expired: get a new one, then repeat the request once.
      return auth.refresh().pipe(
        catchError((refreshError: unknown) => {
          auth.clearSession();
          router.navigate(['/login'], { queryParams: { expired: 1, returnUrl: router.url } });
          return throwError(() => refreshError);
        }),
        switchMap((fresh) => next(withToken(request, fresh.token))),
      );
    }),
  );
};

function withToken(request: HttpRequest<unknown>, token?: string): HttpRequest<unknown> {
  return token ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : request;
}