import { DatePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { SponsorshipService } from '../../../Core/Services/sponsorship';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  imports: [DatePipe],
  selector: 'app-sponsorship-requests',
  styleUrl: './sponsorship-requests.css',
  templateUrl: './sponsorship-requests.html',
})
export class SponsorshipRequests {
  private readonly api = inject(SponsorshipService);

  protected readonly requests = rxResource({
    stream: () => this.api.getSponsorshipRequests(),
  });

  protected approveRequest(id: number) {
    const confirmed = confirm(
      'Are you sure you want to approve this sponsorship request?',
    );

    if (!confirmed) return;

    this.api.approveSponsorship(id).subscribe({
      next: () => {
        alert('Sponsorship request approved successfully.');
        this.requests.reload();
      },
     error: (error: HttpErrorResponse) => {
  alert(error.error?.detail || 'Failed to approve sponsorship request.');
  console.error(error);
},
    });
  }

  protected rejectRequest(id: number) {
    const reason = prompt('Please enter the reason for rejection:');

    if (reason === null) return;

    if (!reason.trim()) {
      alert('Rejection reason is required.');
      return;
    }

    this.api.rejectSponsorship(id, reason.trim()).subscribe({
      next: () => {
        alert('Sponsorship request rejected successfully.');
        this.requests.reload();
      },
     error: (error: HttpErrorResponse) => {
  alert(error.error?.detail || 'Failed to reject sponsorship request.');
  console.error(error);
},
    });
  }
}