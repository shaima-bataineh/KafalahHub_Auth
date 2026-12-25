import { Component, inject, input, signal, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BeneficiaryService } from '../../Core/Services/beneficiary';
import {PublicBeneficiaryDetails,BeneficiaryStaffDetails,BeneficiaryHistory} from '../../Models/beneficiary';
import { Jod } from '../../Shared/Pipes/jod';
import { NotFound } from '../not-found/not-found';
import { Reveal } from '../../Shared/Directive/reveal';
import { DatePipe } from '@angular/common';
import { environment } from '../../../environments/environment';

@Component({
  selector: 'app-child-details',
  standalone: true,
  imports: [RouterLink, Jod, NotFound, Reveal,DatePipe],
  templateUrl: './child-details.html',
})
export class ChildDetails implements OnInit {
  readonly id = input.required<string>();

  private readonly beneficiaryService = inject(BeneficiaryService);

  protected readonly child = signal<
    PublicBeneficiaryDetails | BeneficiaryStaffDetails | null
  >(null);
// history
  protected readonly history =signal<BeneficiaryHistory| null>(null);
  protected readonly isHistoryLoading = signal(false);
  protected readonly historyError = signal(false);

  protected readonly isLoading = signal(true);
  protected readonly hasError = signal(false);

  //img
    protected readonly apiBaseUrl = environment.apiUrl.replace('/api', '');

  ngOnInit(): void {
    const beneficiaryId = Number(this.id());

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
