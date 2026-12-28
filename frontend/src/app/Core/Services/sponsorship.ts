import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment';
import { PaginatedResponse } from '../../Models/PaginatedResponse';
import { SponsorSponsorship, StaffSponsorship } from '../../Models/sponsor-sponsorship';
import { SponsorshipRequest } from '../../Models/sponsorship-request';
import { CreateSponsorshipRequest } from '../../Models/create-sponsorship-request';

@Injectable({ providedIn: 'root' })
export class SponsorshipService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/Sponsorships`;
  
  getAllSponsorships(pageNumber: number = 1, pageSize: number = 10, status?: string) {
    const params: Record<string, string | number> = { pageNumber, pageSize };
    if (status) {
      params['status'] = status;
    }
  
    return this.http.get<PaginatedResponse<StaffSponsorship>>(this.url, { params });
  }
  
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
createSponsorshipRequest(request: CreateSponsorshipRequest) {
  return this.http.post(
    this.url,
    request
  );
}
}