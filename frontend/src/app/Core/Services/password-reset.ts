import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ForgotPasswordRequest, ResetPasswordRequest } from '../../Models/password-reset';

/** Asks for a reset link by email and sets a new password with it. */
@Injectable({ providedIn: 'root' })
export class PasswordReset {
  private readonly http = inject(HttpClient);
  private readonly authUrl = `${environment.apiUrl}/auth`;

  forgotPassword(request: ForgotPasswordRequest): Observable<void> {
    return this.http
      .post(`${this.authUrl}/forgot-password`, request)
      .pipe(map(() => undefined));
  }

  resetPassword(request: ResetPasswordRequest): Observable<void> {
    return this.http
      .post(`${this.authUrl}/reset-password`, request)
      .pipe(map(() => undefined));
  }
}