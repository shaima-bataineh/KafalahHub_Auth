import { DatePipe, NgClass } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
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


  protected readonly selectedStatus = signal('');


  goToPaymentsDonation(id: number) {

    this.router.navigate([id], { relativeTo: this.route });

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