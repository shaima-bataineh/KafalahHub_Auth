import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuditLogEntry, AuditLogQuery } from '../../Models/audit-log';
import { PagedResult } from '../../Models/paged';

/** Reads the audit log. Admin only. */
@Injectable({ providedIn: 'root' })
export class AuditLogService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/AuditLogs`;

  search(query: AuditLogQuery): Observable<PagedResult<AuditLogEntry>> {
    let params = new HttpParams()
      .set('pageNumber', query.pageNumber)
      .set('pageSize', query.pageSize);
    if (query.userId !== undefined) params = params.set('userId', query.userId);
    if (query.action) params = params.set('action', query.action);
    if (query.from) params = params.set('from', query.from);
    if (query.to) params = params.set('to', query.to);
    return this.http.get<PagedResult<AuditLogEntry>>(this.url, { params });
  }

  actions(): Observable<string[]> {
    return this.http.get<string[]>(`${this.url}/actions`);
  }
}