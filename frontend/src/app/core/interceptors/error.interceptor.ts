import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';
import { ProblemDetails } from '../models/problem-details.model';

/** Last-chance error interceptor — runs after refreshInterceptor has already handled 401s.
 * Normalizes the API's ProblemDetails shape and logs unexpected failures. UI-level toast/
 * snackbar surfacing is wired up per-feature from Phase 1 onward, once there's a design for it. */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse && error.status !== 401) {
        const problem = error.error as ProblemDetails | undefined;
        console.error(`[API error] ${req.method} ${req.url} -> ${error.status}`, problem?.title ?? error.message);
      }
      return throwError(() => error);
    }),
  );
};
