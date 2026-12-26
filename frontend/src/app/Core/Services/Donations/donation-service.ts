import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { PaginatedResponse } from '../../../Models/PaginatedResponse';
import {
  SponsorDonationHistoryItemDto,
  SponsorshipDonationItemDto,
  StaffDonationFilters,
  StaffDonationListItemDto,
} from '../../../Models/donation';

@Service()
export class DonationService {


  private readonly baseUrl = `${environment.apiUrl}/Donations`;


  private readonly http = inject(HttpClient);


  getMyDonations(pageNumber: number = 1, pageSize: number = 10, status?: string) {

    const params: Record<string, string | number> = { pageNumber, pageSize };
    if (status) {
      params['status'] = status;
    }
    return this.http.get<PaginatedResponse<SponsorDonationHistoryItemDto>>(`${this.baseUrl}/my`, { params });
  }

  getSponserReceipt(donationId: number) {
    return this.http.get(`${this.baseUrl}/${donationId}/receipt`, { responseType: 'blob' });
  }


  getAllDonations(
    pageNumber: number = 1,
    pageSize: number = 10,
    filters: StaffDonationFilters = {},
  ) {
    const params: Record<string, string | number> = { pageNumber, pageSize };
    if (filters.status) {
      params['status'] = filters.status;
    }
    if (filters.fromDate) {
      params['fromDate'] = filters.fromDate;
    }
    if (filters.toDate) {
      params['toDate'] = filters.toDate;
    }
    if (filters.needCategoryId) {
      params['needCategoryId'] = filters.needCategoryId;
    }
    if (filters.sponsorId) {
      params['sponsorId'] = filters.sponsorId;
    }
    return this.http.get<PaginatedResponse<StaffDonationListItemDto>>(`${this.baseUrl}`, { params });
  }
  getDonationsBySponsorshipId(
    sponsorshipId: number,
    pageNumber: number = 1,
    pageSize: number = 10,
    status?: string,
  ) {
    const params: Record<string, string | number> = { pageNumber, pageSize };
    if (status) {
      params['status'] = status;
    }
    return this.http.get<PaginatedResponse<SponsorshipDonationItemDto>>(
      `${this.baseUrl}/sponsorship/${sponsorshipId}`,
      { params },
    );
  }


}
