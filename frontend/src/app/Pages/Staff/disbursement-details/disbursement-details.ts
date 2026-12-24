import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { DisbursementService } from '../../../Core/Services/Disbursements/disbursement-service';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { BeneficiaryFinancialSummaryDto, DisbursementDto } from '../../../Models/disbursement';
import { Jod } from '../../../Shared/Pipes/jod';

@Component({
  imports: [DatePipe, Jod, RouterLink],
  selector: 'app-disbursement-details',
  styleUrl: './disbursement-details.css',
  templateUrl: './disbursement-details.html',
})
export class DisbursementDetails implements OnInit {
  // apiOrigin = environment.apiUrl.replace(/\/api\/?$/, '');
  readonly apiOrigin = new URL(environment.apiUrl).origin;
  ngOnInit(): void {
    this.LoadDetailsDisbrusment()
  }
  private route = inject(ActivatedRoute);
  private disbursementService = inject(DisbursementService);

  disbrusmentId = Number(this.route.snapshot.paramMap.get('id'));
  item = signal<DisbursementDto | null>(null);
  financialSummary = signal<BeneficiaryFinancialSummaryDto | null>(null);
  loadingSummary = signal(false);
  summaryError = signal('')
  loading = signal(false)
  error = signal('');


  LoadDetailsDisbrusment() {

    this.loading.set(true);
    this.disbursementService.getDisbursementById(this.disbrusmentId).pipe(finalize(() => this.loading.set(false))).subscribe(
      {
        next: (value) => {
          this.item.set(value);
          console.log(value)
        },
        error: (err) => {
          console.log(err)
          this.error.set("Failed to load disbursement details");
        },
      }
    );
  }

  loadFinancialSummary() {
    const current = this.item();
    if (!current) return;

    this.loadingSummary.set(true);
    this.summaryError.set('');

    this.disbursementService
      .getFinancialSummary(current.beneficiaryId, current.needCategoryId)
      .pipe(finalize(() => this.loadingSummary.set(false)))
      .subscribe({
        next: (value) => {
          this.financialSummary.set(value);
        },
        error: (err) => {
          console.log(err);
          this.summaryError.set(apiErrorMessage(err));
        },
      });
  }

  isImageFile(url: string | null): boolean {
    if (!url) return false;
    return /\.(jpg|jpeg|png|webp|gif)(\?.*)?$/i.test(url);
  }

  getStatusBadgeClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'requested':
        return 'bg-warning-subtle text-warning-emphasis border border-warning-subtle';
      case 'approved':
        return 'bg-info-subtle text-info-emphasis border border-info-subtle';
      case 'paid':
        return 'bg-success-subtle text-success-emphasis border border-success-subtle';
      case 'rejected':
        return 'bg-danger-subtle text-danger-emphasis border border-danger-subtle';
      default:
        return 'text-bg-secondary';
    }
  }

}