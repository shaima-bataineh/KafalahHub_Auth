import { Component, inject, input, signal, OnInit } from '@angular/core';
import { RouterLink,Router } from '@angular/router';
import { BeneficiaryService } from '../../Core/Services/beneficiary';
import {PublicBeneficiaryDetails,BeneficiaryStaffDetails,BeneficiaryHistory} from '../../Models/beneficiary';
import { Jod } from '../../Shared/Pipes/jod';
import { NotFound } from '../not-found/not-found';
import { Reveal } from '../../Shared/Directive/reveal';
import { DatePipe } from '@angular/common';
import { environment } from '../../../environments/environment';
import { BeneficiaryStatus } from '../../Models/beneficiary-enums';
import { MatDialog } from '@angular/material/dialog';
import { BeneficiaryForm } from '../Admin/beneficiaries/beneficiary-form/beneficiary-form';
import { Auth } from '../../Core/Services/auth';
import { SponsorshipService } from '../../Core/Services/sponsorship';
import { FormsModule } from '@angular/forms';
import { apiErrorMessage } from '../../Core/Utils/api-error';

@Component({
  selector: 'app-child-details',
  standalone: true,
  imports: [RouterLink, Jod, NotFound, Reveal,DatePipe,FormsModule],
  templateUrl: './child-details.html',
  styleUrl: './child-details.css',
})
export class ChildDetails implements OnInit {
//
  private readonly router = inject(Router);
  // Authentication
  private readonly auth = inject(Auth);

  protected readonly session = this.auth.session;

  protected get isSponsor(): boolean {
    return this.session()?.role === 'Sponsor';
  }

  protected get isGuest(): boolean {
    return !this.session();
  }

protected get isManagementPage(): boolean {
  return this.router.url.startsWith('/admin/') ||
         this.router.url.startsWith('/staff/');
}
  readonly id = input.required<string>();

  private readonly beneficiaryService = inject(BeneficiaryService);

  private readonly dialog = inject(MatDialog);

  private readonly sponsorshipService = inject(SponsorshipService);
  protected readonly child = signal<
    PublicBeneficiaryDetails | BeneficiaryStaffDetails | null
  >(null);
// historyؤ
  protected readonly history =signal<BeneficiaryHistory| null>(null);
  protected readonly isHistoryLoading = signal(false);
  protected readonly historyError = signal(false);

  protected readonly isLoading = signal(true);
  protected readonly hasError = signal(false);

  // change status
  protected readonly isStatusUpdating = signal(false);
  protected readonly statusUpdateError = signal(false);
  protected readonly statusUpdateSuccess = signal(false);

  // Sponsorship request
  protected readonly isSubmittingRequest = signal(false);
  protected readonly requestSuccess = signal(false);
  protected readonly requestError = signal('');
  protected readonly showSponsorshipModal = signal(false);
  protected readonly monthlyAmount = signal<number | null>(null);
  //img
    protected readonly apiBaseUrl = environment.apiUrl.replace('/api', '');

  ngOnInit(): void {
  this.loadBeneficiary();
}

private loadBeneficiary(): void {
  const beneficiaryId = Number(this.id());

  this.isLoading.set(true);
  this.hasError.set(false);

  this.beneficiaryService.getDetails(beneficiaryId).subscribe({
    next: (data) => {
      this.child.set(data);
      this.isLoading.set(false);

      if (this.isStaffProfile(data)) {
        this.loadHistory(beneficiaryId);
      }
    },
    error: (err) => {
      console.error('Error loading beneficiary details:', err);
      this.hasError.set(true);
      this.isLoading.set(false);
    },
  });
}

// open edit dialog
protected openEditDialog(): void {
  const dialogRef = this.dialog.open(BeneficiaryForm, {
    width: '700px',
    maxWidth: '90vw',
    maxHeight: '80vh',
    autoFocus: false,
    panelClass: 'beneficiary-dialog-panel',
    data: {
      mode: 'edit',
      id: Number(this.id()),
    },
  });

  dialogRef.afterClosed().subscribe(result => {
    if (result === true) {
      this.loadBeneficiary();
    }
  });
}

  // firstname fullname
  protected getDisplayName(
  profile: PublicBeneficiaryDetails | BeneficiaryStaffDetails
): string {
  return 'fullName' in profile ? profile.fullName : profile.firstName;
}

protected isStaffProfile(
  profile: PublicBeneficiaryDetails | BeneficiaryStaffDetails
): profile is BeneficiaryStaffDetails {
  return 'status' in profile;
}

//change status
protected getNextStatus(
  status: BeneficiaryStatus
): BeneficiaryStatus | null {
  if (status === BeneficiaryStatus.Waiting) {
    return BeneficiaryStatus.Inactive;
  }

  if (status === BeneficiaryStatus.Inactive) {
    return BeneficiaryStatus.Waiting;
  }

  return null;
}

protected updateStatus(): void {
  const current = this.child();

  if (!current || !this.isStaffProfile(current)) {
    return;
  }

  const nextStatus = this.getNextStatus(current.status);

  if (nextStatus === null) {
    return;
  }

  this.isStatusUpdating.set(true);
  this.statusUpdateError.set(false);
  this.statusUpdateSuccess.set(false);

  this.beneficiaryService
    .updateStatus(Number(this.id()), { status: nextStatus })
    .subscribe({
      next: () => {
        this.child.update(profile =>
          profile && this.isStaffProfile(profile)
            ? { ...profile, status: nextStatus }
            : profile
        );

            this.isStatusUpdating.set(false);
            this.statusUpdateSuccess.set(true);
      },
      error: (err) => {
        console.error('Error updating beneficiary status:', err);
        this.isStatusUpdating.set(false);
        this.statusUpdateError.set(true);
     },
    });
    
}

// Sponsorship request
protected requestSponsorship(): void {
  const current = this.child();
  const amount = this.monthlyAmount();

  if (
    !current ||
    this.isStaffProfile(current) ||
    !this.isSponsor ||
    this.isSubmittingRequest() ||
    amount === null ||
    amount < current.monthlyNeed
  ) {
    return;
  }

  this.isSubmittingRequest.set(true);
  this.requestSuccess.set(false);
  this.requestError.set('');

  this.sponsorshipService.createSponsorshipRequest({
    beneficiaryId: Number(this.id()),
    monthlyAmount: amount
  }).subscribe({
    next: () => {
      this.isSubmittingRequest.set(false);
      this.showSponsorshipModal.set(false);
      this.requestSuccess.set(true);
    },
   error: (err) => {
  console.error('Error creating sponsorship request:', err);
  this.isSubmittingRequest.set(false);
  this.requestError.set(apiErrorMessage(err));
}
  });
}

protected openSponsorshipModal(): void {
  const current = this.child();

  if (!current || this.isStaffProfile(current)) return;

  this.monthlyAmount.set(current.monthlyNeed);
  this.showSponsorshipModal.set(true);
}

// history load
private loadHistory(id: number): void {
  this.isHistoryLoading.set(true);
  this.historyError.set(false);

  this.beneficiaryService.getHistory(id).subscribe({
    next: (data) => {
      this.history.set(data);
      this.isHistoryLoading.set(false);
    },
    error: (err) => {
      console.error('Error loading beneficiary history:', err);
      this.historyError.set(true);
      this.isHistoryLoading.set(false);
    },
  });
}
}
