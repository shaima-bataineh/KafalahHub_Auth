import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import { RegisterRequest } from '../../Models/register';

/** Creates a new sponsor account. The user still has to log in afterwards. */
@Injectable({ providedIn: 'root' })
export class Registration {
  private readonly http = inject(HttpClient);

  register(request: RegisterRequest): Observable<void> {
    return this.http
      .post(`${environment.apiUrl}/auth/register`, request)
      .pipe(map(() => undefined));
  }
}