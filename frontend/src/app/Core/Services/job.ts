import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { RecurringJob } from '../../Models/job';

/** Lists the recurring jobs and runs one now. Admin only. */
@Injectable({ providedIn: 'root' })
export class JobService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/Jobs`;

  getAll(): Observable<RecurringJob[]> {
    return this.http.get<RecurringJob[]>(this.url);
  }

  trigger(id: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.url}/${id}/trigger`, {});
  }
}