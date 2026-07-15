import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, finalize, shareReplay, tap } from 'rxjs';
import { CurrentUser } from '../models/user.model';
import { SessionStore } from './session.store';

interface RefreshResponse {
  accessToken: string;
  user: CurrentUser;
}

/** Coalesces concurrent 401s behind a single in-flight refresh call via shareReplay, so N
 * simultaneous requests failing at once trigger exactly one POST /auth/refresh-token. */
@Injectable({ providedIn: 'root' })
export class TokenRefreshService {
  private readonly http = inject(HttpClient);
  private readonly sessionStore = inject(SessionStore);
  private inFlight$: Observable<RefreshResponse> | null = null;

  refresh(): Observable<RefreshResponse> {
    this.inFlight$ ??= this.http.post<RefreshResponse>('/api/v1/auth/refresh-token', {}, { withCredentials: true }).pipe(
      tap((response) => this.sessionStore.updateAccessToken(response.accessToken)),
      finalize(() => (this.inFlight$ = null)),
      shareReplay(1),
    );
    return this.inFlight$;
  }
}
