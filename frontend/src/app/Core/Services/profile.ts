import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { BehaviorSubject, catchError, combineLatest, distinctUntilChanged, map, of, switchMap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { UserProfile } from '../../Models/user';
import { Auth } from './auth';

/** The profile (name, email) of the logged-in user. It is empty when nobody is logged in. */
@Injectable({ providedIn: 'root' })
export class Profile {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(Auth);
  private readonly reload = new BehaviorSubject<void>(undefined);

  readonly current = toSignal(
    combineLatest([
      toObservable(this.auth.session).pipe(
        map((session) => session?.email ?? null),
        distinctUntilChanged(), // a token refresh must not reload the profile
      ),
      this.reload,
    ]).pipe(
      switchMap(([email]) =>
        email
          ? this.http.get<UserProfile>(`${environment.apiUrl}/users/me`).pipe(catchError(() => of(null)))
          : of(null),
      ),
    ),
    { initialValue: null },
  );

  /** Loads the profile again, for example after the user edited it. */
  refresh(): void {
    this.reload.next();
  }
}