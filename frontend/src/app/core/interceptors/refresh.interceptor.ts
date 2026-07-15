import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';
import { SessionStore } from '../auth/session.store';
import { TokenRefreshService } from '../auth/token-refresh.service';

const REFRESH_URL_FRAGMENT = '/auth/refresh-token';

export const refreshInterceptor: HttpInterceptorFn = (req, next) => {
  const tokenRefreshService = inject(TokenRefreshService);
  const sessionStore = inject(SessionStore);
  const router = inject(Router);

  return next(req).pipe(
    catchError((error: unknown) => {
      const isUnauthorized = error instanceof HttpErrorResponse && error.status === 401;
      const isRefreshCall = req.url.includes(REFRESH_URL_FRAGMENT);

      if (!isUnauthorized || isRefreshCall) return throwError(() => error);

      return tokenRefreshService.refresh().pipe(
        switchMap((refreshed) =>
          next(req.clone({ setHeaders: { Authorization: `Bearer ${refreshed.accessToken}` } })),
        ),
        catchError((refreshError: unknown) => {
          sessionStore.clear();
          router.navigate(['/auth/login']);
          return throwError(() => refreshError);
        }),
      );
    }),
  );
};
