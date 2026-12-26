import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { DisbursementService } from '../../Core/Services/Disbursements/disbursement-service';
import { apiErrorMessage } from '../../Core/Utils/api-error';
import { ChildDisbursementsForSponsorDto } from '../../Models/disbursement';
import { Jod } from '../../Shared/Pipes/jod';

@Component({
  imports: [DatePipe, Jod, RouterLink],
  selector: 'app-sponsorship-disbursement',
  styleUrl: './sponsorship-disbursement.css',
  templateUrl: './sponsorship-disbursement.html',
})
export class SponsorshipDisbursement implements OnInit {
  private disbursementService = inject(DisbursementService);
  private route = inject(ActivatedRoute);

  beneficiaryId = Number(this.route.snapshot.paramMap.get('beneficiaryId'));

  disbursement = signal<ChildDisbursementsForSponsorDto | null>(null);
  loading = signal(true);
  error = signal('');

  ngOnInit(): void {
    this.loading.set(true);
    this.error.set('');

    this.disbursementService
      .getDisbursementBenifiById(this.beneficiaryId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (response) => {
          this.disbursement.set(response);
        },
        error: (err) => {
          this.error.set(apiErrorMessage(err));
        },
      });
  }
}
