import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment';
import { SponsorSponsorship } from '../../Models/sponsor-sponsorship';

@Injectable({ providedIn: 'root' })
export class SponsorshipService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/Sponsorships`;

  getMySponsorships(status?: string) {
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
}