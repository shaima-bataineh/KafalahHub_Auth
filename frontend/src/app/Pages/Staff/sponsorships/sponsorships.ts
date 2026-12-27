import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, computed, inject, signal, TemplateRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import {
  MatDialog,
  MatDialogActions,
  MatDialogClose,
  MatDialogContent,
  MatDialogTitle,
} from '@angular/material/dialog';
import { ActivatedRoute, Router } from '@angular/router';
import { Auth } from '../../../Core/Services/auth';
import { SponsorshipService } from '../../../Core/Services/sponsorship';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { StaffSponsorship } from '../../../Models/sponsor-sponsorship';
import { PaginationControls } from '../../../Shared/Components/pagination-controls/pagination-controls';
import { Pagination } from '../../../Shared/Directive/pagination';

@Component({
  imports: [
    PaginationControls,
    CurrencyPipe,
    DatePipe,
    FormsModule,
    MatButtonModule,
    MatDialogActions,
    MatDialogContent,
    MatDialogTitle,
    MatDialogClose,
  ],
  selector: 'app-sponsorships',
  styleUrl: './sponsorships.css',
  templateUrl: './sponsorships.html',
})
export class Sponsorships extends Pagination<StaffSponsorship> {
  private sponsorshipService = inject(SponsorshipService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private auth = inject(Auth);
  readonly dialog = inject(MatDialog);

  status: string = this.route.snapshot.queryParamMap.get('status') || '';
  actionError = signal('');

  isCaseOfficer = computed(
    () => (this.auth.session()?.role ?? this.auth.snapshot()?.role) === 'CaseOfficer',
  );

  getData(page: number, size: number) {
    return this.sponsorshipService.getAllSponsorships(page, size, this.status);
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

  goToPayments(id: number) {
    this.router.navigate([id, 'payments'], { relativeTo: this.route });
  }

  confirmEndSponsorship(id: number, template: TemplateRef<unknown>) {
    const dialogRef = this.dialog.open(template, { width: '420px' });
    dialogRef.afterClosed().subscribe((result) => {
      if (result === true) {
        this.endSponsorship(id);
      }
    });
  }

  endSponsorship(id: number) {
    this.actionError.set('');
    this.sponsorshipService.endSponsorship(id).subscribe({
      next: () => {
        this.loadItem();
      },
      error: (err) => {
        console.error('Failed to end sponsorship:', err);
        this.actionError.set(apiErrorMessage(err));
      },
    });
  }

  getStatusBadgeClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'active':
        return 'bg-success-subtle text-success-emphasis border border-success-subtle';
      case 'requested':
        return 'bg-warning-subtle text-warning-emphasis border border-warning-subtle';
      case 'paused':
        return 'bg-info-subtle text-info-emphasis border border-info-subtle';
      case 'ended':
        return 'bg-secondary-subtle text-secondary-emphasis border border-secondary-subtle';
      case 'rejected':
        return 'bg-danger-subtle text-danger-emphasis border border-danger-subtle';
      default:
        return 'text-bg-secondary';
    }
  }
}
