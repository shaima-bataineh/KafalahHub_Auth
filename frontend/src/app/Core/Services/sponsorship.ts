import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment';
import { SponsorSponsorship } from '../../Models/sponsor-sponsorship';
import { SponsorshipRequest } from '../../Models/sponsorship-request';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class SponsorshipService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/Sponsorships`;
  
  getMySponsorships(status?: string): Observable<SponsorSponsorship[]> {
    return this.http.get<SponsorSponsorship[]>(
      `${this.url}/my-sponsorships`,
      {
        params: status ? { status } : {},
      },
    );
  }
  endSponsorship(sponsorshipId: number) {
  return this.http.put(
    `${this.url}/${sponsorshipId}/end`,
    {},
  );
}
getSponsorshipRequests() {
  return this.http.get<SponsorshipRequest[]>(
    `${this.url}/requests`
  );
}

approveSponsorship(sponsorshipId: number) {
  return this.http.put(
    `${this.url}/${sponsorshipId}/approve`,
    {}
  );
}

rejectSponsorship(sponsorshipId: number, reason: string) {
  return this.http.put(
    `${this.url}/${sponsorshipId}/reject`,
    {
      reason: reason
    }
  );
}
}