import { Injectable, computed, signal } from '@angular/core';
import { CurrentUser, ResumeParseStatus } from '../models/user.model';

/** Holds the authenticated session in memory only (never localStorage) to limit XSS blast
 * radius — see plan Auth Flow Design. Hydrated from GET /auth/me on app bootstrap once
 * Phase 1's AuthController exists; empty/unauthenticated by default until then. */
@Injectable({ providedIn: 'root' })
export class SessionStore {
  private readonly _accessToken = signal<string | null>(null);
  private readonly _currentUser = signal<CurrentUser | null>(null);

  readonly accessToken = this._accessToken.asReadonly();
  readonly currentUser = this._currentUser.asReadonly();
  readonly isAuthenticated = computed(() => this._currentUser() !== null);

  setSession(accessToken: string, user: CurrentUser): void {
    this._accessToken.set(accessToken);
    this._currentUser.set(user);
  }

  updateAccessToken(accessToken: string): void {
    this._accessToken.set(accessToken);
  }

  clear(): void {
    this._accessToken.set(null);
    this._currentUser.set(null);
  }

  hasRole(role: string): boolean {
    return this._currentUser()?.roles.includes(role) ?? false;
  }

  hasPermission(permissionCode: string): boolean {
    return this._currentUser()?.permissions.includes(permissionCode) ?? false;
  }

  /** Optimistic local update after the onboarding review step saves — avoids an extra /auth/me
   * round-trip just to unblock candidateOnboardingCompleteGuard. */
  updateResumeParseStatus(status: ResumeParseStatus): void {
    const user = this._currentUser();
    if (user) this._currentUser.set({ ...user, resumeParseStatus: status });
  }

  /** Replaces the cached user after a profile edit — the response from PUT /auth/me. */
  updateUser(user: CurrentUser): void {
    this._currentUser.set(user);
  }
}
