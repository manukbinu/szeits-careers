import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, of, switchMap, tap } from 'rxjs';
import { CurrentUser } from '../models/user.model';
import {
  ChangePasswordRequest,
  ForgotPasswordRequest,
  LoginRequest,
  LoginResponse,
  RegisterRequest,
  ResendVerificationEmailRequest,
  ResetPasswordRequest,
  UpdateProfileRequest,
  VerifyEmailRequest,
} from './auth.models';
import { SessionStore } from './session.store';
import { TokenRefreshService } from './token-refresh.service';

const BASE_URL = '/api/v1/auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly sessionStore = inject(SessionStore);
  private readonly tokenRefreshService = inject(TokenRefreshService);

  register(request: RegisterRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${BASE_URL}/register`, request);
  }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${BASE_URL}/login`, request, { withCredentials: true }).pipe(
      tap((response) => this.sessionStore.setSession(response.accessToken, response.user)),
    );
  }

  logout(): Observable<void> {
    return this.http.post<void>(`${BASE_URL}/logout`, {}, { withCredentials: true }).pipe(
      tap(() => this.sessionStore.clear()),
    );
  }

  logoutAll(): Observable<void> {
    return this.http.post<void>(`${BASE_URL}/logout-all`, {}, { withCredentials: true }).pipe(
      tap(() => this.sessionStore.clear()),
    );
  }

  verifyEmail(request: VerifyEmailRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${BASE_URL}/verify-email`, request);
  }

  resendVerificationEmail(request: ResendVerificationEmailRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${BASE_URL}/resend-verification-email`, request);
  }

  forgotPassword(request: ForgotPasswordRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${BASE_URL}/forgot-password`, request);
  }

  resetPassword(request: ResetPasswordRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${BASE_URL}/reset-password`, request);
  }

  changePassword(request: ChangePasswordRequest): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${BASE_URL}/change-password`, request);
  }

  fetchCurrentUser(): Observable<CurrentUser> {
    return this.http.get<CurrentUser>(`${BASE_URL}/me`);
  }

  updateProfile(request: UpdateProfileRequest): Observable<CurrentUser> {
    return this.http.put<CurrentUser>(`${BASE_URL}/me`, request).pipe(
      tap((user) => this.sessionStore.updateUser(user)),
    );
  }

  /** Called once on app bootstrap. The access token lives in memory only (see SessionStore),
   * so a page refresh always wipes it — the httpOnly refresh cookie is the only thing that can
   * restore a session. Silently resolves to "no session" (does not throw) if there's no valid
   * cookie, so a first-time visitor isn't shown an error on load. */
  tryRestoreSession(): Observable<boolean> {
    return this.tokenRefreshService.refresh().pipe(
      switchMap(() => this.fetchCurrentUser()),
      tap((user) => this.sessionStore.setSession(this.sessionStore.accessToken()!, user)),
      switchMap(() => of(true)),
      catchError(() => {
        this.sessionStore.clear();
        return of(false);
      }),
    );
  }
}
