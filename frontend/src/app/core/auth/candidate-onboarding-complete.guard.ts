import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionStore } from './session.store';

/** Blocks the real candidate dashboard/applications/profile until onboarding is confirmed —
 * gated on ManuallyReviewed specifically (not just "uploaded"), since StubResumeParser leaves
 * structured fields empty and only an explicit profile save reaches the terminal state. */
export const candidateOnboardingCompleteGuard: CanActivateFn = () => {
  const sessionStore = inject(SessionStore);
  const router = inject(Router);

  if (sessionStore.currentUser()?.resumeParseStatus === 'ManuallyReviewed') return true;

  return router.createUrlTree(['/candidate/onboarding']);
};
