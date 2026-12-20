import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ChangePasswordRequest, UpdateProfileRequest, UserProfile } from '../../Models/user';
import { Profile } from './profile';

/** Edits the logged-in user's own account: profile data and password. */
@Injectable({ providedIn: 'root' })
export class Account {
  private readonly http = inject(HttpClient);
  private readonly profile = inject(Profile);
  private readonly url = `${environment.apiUrl}/users/me`;

  load(): Observable<UserProfile> {
    return this.http.get<UserProfile>(this.url);
  }

  updateProfile(request: UpdateProfileRequest): Observable<UserProfile> {
    return this.http.put<UserProfile>(this.url, request).pipe(tap(() => this.profile.refresh()));
  }

  changePassword(request: ChangePasswordRequest): Observable<void> {
    return this.http.put(`${this.url}/password`, request).pipe(map(() => undefined));
  }
}