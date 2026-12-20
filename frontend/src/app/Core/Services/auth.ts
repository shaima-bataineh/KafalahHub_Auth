import { HttpClient } from '@angular/common/http';
import { Injectable, afterNextRender, inject, signal } from '@angular/core';
import { Observable, finalize, map, shareReplay, tap, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse, RefreshRequest, Session } from '../../Models/auth';
import { TokenStorage } from './token-storage';

/** Login, logout and token refresh. Talks to /auth and keeps the current session. */
@Injectable({ providedIn: 'root' })
export class Auth {
  private readonly http = inject(HttpClient);
  private readonly storage = inject(TokenStorage);
  private readonly authUrl = `${environment.apiUrl}/auth`;

  private readonly state = signal<Session | null>(null);
  /** Session for the screens (navbar, menus). It changes when the user logs in or out. */
  readonly session = this.state.asReadonly();

  private refreshing$: Observable<Session> | null = null;

  constructor() {
    // Load after the first render so the browser matches the HTML the server rendered.
    afterNextRender(() => this.state.set(this.storage.read()));
  }

  /** The session read straight from storage. Guards and the interceptor use this one. */
  snapshot(): Session | null {
    return this.storage.read();
  }

  login(request: LoginRequest): Observable<Session> {
    return this.http.post<LoginResponse>(`${this.authUrl}/login`, request).pipe(
      map((response): Session => ({ ...response, email: request.email })),
      tap((session) => this.start(session)),
    );
  }

  /**
   * Gets a new token. A refresh token works only once, so parallel callers
   * share one request. A second use would end every session of the user.
   */
  refresh(): Observable<Session> {
    const current = this.snapshot();
    if (!current) {
      return throwError(() => new Error('There is no session to refresh.'));
    }

    this.refreshing$ ??= this.http
      .post<LoginResponse>(`${this.authUrl}/refresh`, {
        refreshToken: current.refreshToken,
      } satisfies RefreshRequest)
      .pipe(
        map((response): Session => ({ ...response, email: current.email })),
        tap((session) => this.start(session)),
        finalize(() => (this.refreshing$ = null)),
        shareReplay(1),
      );
    return this.refreshing$;
  }

  logout(): void {
    const current = this.snapshot();
    this.clearSession();
    if (current) {
      // Best effort: this device is already logged out even if the call fails.
      this.http
        .post(`${this.authUrl}/logout`, { refreshToken: current.refreshToken })
        .subscribe({ error: () => undefined });
    }
  }

  /** Removes the saved session on this device without calling the API. */
  clearSession(): void {
    this.storage.clear();
    this.state.set(null);
  }

  private start(session: Session): void {
    this.storage.save(session);
    this.state.set(session);
  }
}