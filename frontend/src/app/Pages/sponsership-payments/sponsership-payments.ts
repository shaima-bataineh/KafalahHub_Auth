import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Auth } from '../../Core/Services/auth';
import { DonationService } from '../../Core/Services/Donations/donation-service';
import { SponsorshipDonationItemDto } from '../../Models/donation';
import { PaginationControls } from '../../Shared/Components/pagination-controls/pagination-controls';
import { Pagination } from '../../Shared/Directive/pagination';

@Component({
  imports: [CurrencyPipe, DatePipe, PaginationControls, FormsModule, RouterLink],
  selector: 'app-sponsership-payments',
  styleUrl: './sponsership-payments.css',
  templateUrl: './sponsership-payments.html',
})
export class SponsershipPayments extends Pagination<SponsorshipDonationItemDto> {
  private donationService = inject(DonationService);
  private auth = inject(Auth);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  sponsorshipId = Number(this.route.snapshot.paramMap.get('id'));
  status: string = this.route.snapshot.queryParamMap.get('status') || '';
  actionError = signal('');
  isSponsor = computed(() => (this.auth.session()?.role ?? this.auth.snapshot()?.role) === 'Sponsor');

  getData(page: number, size: number) {
    return this.donationService.getDonationsBySponsorshipId(
      this.sponsorshipId,
      page,
      size,
      this.status,
    );
  }

  filterByStatus(selectedStatus: string) {
    this.status = selectedStatus;
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: selectedStatus ? { status: selectedStatus } : {},
    });
    this.currentPage.set(1);
    this.loadItem();
  }

  downloadReceipt(id: number) {
    this.actionError.set('');
    this.donationService.getSponserReceipt(id).subscribe({
      next: (blob) => {
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `KafalaHub-Receipt-${id}.pdf`;
        link.click();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
      },
      error: (err) => {
        console.error('Failed to download receipt:', err);
        this.actionError.set('Could not download receipt.');
      },
    });
  }

  getStatusBadgeClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'paid':
        return 'bg-success-subtle text-success-emphasis border border-success-subtle';
      case 'pending':
        return 'bg-warning-subtle text-warning-emphasis border border-warning-subtle';
      case 'failed':
        return 'bg-danger-subtle text-danger-emphasis border border-danger-subtle';
      default:
        return 'text-bg-secondary';
    }
  }
}
