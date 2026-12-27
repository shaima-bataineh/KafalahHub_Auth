import { DatePipe, NgClass } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { DisbursementService } from '../../../Core/Services/Disbursements/disbursement-service';
import { PaymentService } from '../../../Core/Services/Payments/payment-service';
import { SponsorshipService } from '../../../Core/Services/sponsorship';
import { apiErrorMessage } from '../../../Core/Utils/api-error';

@Component({
  selector: 'app-my-sponsorships',
  imports: [DatePipe, NgClass],
  templateUrl: './my-sponsorships.html',
  styleUrl: './my-sponsorships.css',
})
export class MySponsorships {
  private readonly api = inject(SponsorshipService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private paymentService = inject(PaymentService);
  private disbursementService = inject(DisbursementService)


  protected readonly selectedStatus = signal('');
  payingId = signal<number | null>(null);
  paymentLoading = signal<boolean>(false);
  paymentError = signal('');
  goToPaymentsDonation(id: number) {
    this.router.navigate([id, 'payments'], { relativeTo: this.route });
  }

  goToDisbresmentsBenfincay(beneficiaryId: number) {
    this.router.navigate([beneficiaryId, 'disbursements'], { relativeTo: this.route });
  }
  payNow(id: number) {
    this.paymentError.set('');
    this.payingId.set(id);
    this.paymentLoading.set(true);
    this.paymentService.paySponsorship(id).subscribe({
      next: (response) => {
        window.location.href = response.approvalUrl;
      },
      error: (error) => {
        this.payingId.set(null);
        this.paymentLoading.set(false);
        this.paymentError.set(this.errorMessage(error));
      },
    });
  }


  protected readonly sponsorships = rxResource({
    params: () => ({
      status: this.selectedStatus(),
    }),
    stream: ({ params }) =>
      this.api.getMySponsorships(params.status || undefined),
  });

  protected readonly errorMessage = apiErrorMessage;

  endSponsorship(id: number) {
    const confirmed = confirm(
      'Are you sure you want to end this sponsorship?'
    );

    if (!confirmed) return;

    this.api.endSponsorship(id).subscribe({
      next: () => {
        alert('Sponsorship ended successfully.');
        this.sponsorships.reload();
      },
      error: (error) => {
        alert(this.errorMessage(error));
      },
    });
  }
}