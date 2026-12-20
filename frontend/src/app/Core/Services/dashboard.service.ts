import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment';
import { DashboardKpis, SponsorDashboardKpis } from '../../Models/dashboard';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/Dashboard`;

  staff() {
    return this.http.get<DashboardKpis>(this.url);
  }

  sponsor() {
    return this.http.get<SponsorDashboardKpis>(`${this.url}/my`);
  }
}
