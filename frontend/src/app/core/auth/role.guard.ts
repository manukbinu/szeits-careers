import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionStore } from './session.store';

/** Usage: canActivate: [authGuard, roleGuard(['HR', 'Admin'])] — run authGuard first so an
 * unauthenticated user is sent to login rather than /forbidden. */
export const roleGuard = (allowedRoles: string[]): CanActivateFn => {
  return () => {
    const sessionStore = inject(SessionStore);
    const router = inject(Router);

    if (allowedRoles.some((role) => sessionStore.hasRole(role))) return true;

    return router.createUrlTree(['/forbidden']);
  };
};
