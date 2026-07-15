import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { getDashboardRouteForRoles } from './role-names';
import { SessionStore } from './session.store';

/** Guards the '' root path — sends an authenticated visitor to their role dashboard, everyone
 * else to login. Never renders a component itself. */
export const rootRedirectGuard: CanActivateFn = () => {
  const sessionStore = inject(SessionStore);
  const router = inject(Router);

  const user = sessionStore.currentUser();
  const target = user ? getDashboardRouteForRoles(user.roles) : '/auth/login';

  return router.createUrlTree([target]);
};
