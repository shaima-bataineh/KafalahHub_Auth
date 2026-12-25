import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { CreateCategoryDonationDto, CreatePaymentResponseDto, DonationResponseDto } from '../../../Models/payment';

@Service()
export class PaymentService {

  private http = inject(HttpClient)
  private baseUrl = `${environment.apiUrl}/Payments`;

  paySponsorship(sponsorshipId: number) {
    return this.http.post<CreatePaymentResponseDto>(`${this.baseUrl}/sponsorships/${sponsorshipId}/pay`, {})

  }
  createCategoryDonation(dto: CreateCategoryDonationDto) {
    return this.http.post<CreatePaymentResponseDto>(`${this.baseUrl}/donations`, {
      needCategoryId: dto.needCategoryId,
      amount: dto.amount,
    });
  }
  captureOrder(orderId: string) {

    return this.http.post<DonationResponseDto>(`${this.baseUrl}/${orderId}/capture`, {})
  }
}
