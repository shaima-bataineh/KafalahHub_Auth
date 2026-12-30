import { DatePipe } from '@angular/common';
import { Component, inject, signal, TemplateRef } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import {
  MatDialog,
  MatDialogActions,
  MatDialogClose,
  MatDialogContent,
  MatDialogTitle,
} from '@angular/material/dialog';
import { SponsorshipService } from '../../../Core/Services/sponsorship';
import { apiErrorMessage } from '../../../Core/Utils/api-error';

@Component({
  imports: [DatePipe,FormsModule,MatButtonModule,MatDialogActions,MatDialogClose,MatDialogContent,MatDialogTitle,],
  selector: 'app-sponsorship-requests',
  styleUrl: './sponsorship-requests.css',
  templateUrl: './sponsorship-requests.html',
})
export class SponsorshipRequests {
  private readonly api = inject(SponsorshipService);
  readonly dialog = inject(MatDialog);

  protected readonly actionError = signal('');

  protected readonly rejectionReason = signal('');

  protected readonly requests = rxResource({
    stream: () => this.api.getSponsorshipRequests(),
  });

  protected confirmApprove(id: number, template: TemplateRef<unknown>) {
    const dialogRef = this.dialog.open(template, { width: '420px' });

    dialogRef.afterClosed().subscribe((result) => {
      if (result === true) {
        this.approveRequest(id);
      }
    });
  }

  protected confirmReject(id: number, template: TemplateRef<unknown>) {
    this.rejectionReason.set('');

    const dialogRef = this.dialog.open(template, { width: '420px' });

    dialogRef.afterClosed().subscribe((result) => {
      if (result === true) {
        const reason = this.rejectionReason().trim();

        if (reason) {
          this.rejectRequest(id, reason);
        }
      }
    });
  }

  private approveRequest(id: number) {
    this.actionError.set('');

    this.api.approveSponsorship(id).subscribe({
      next: () => {
        this.requests.reload();
      },
      error: (err) => {
        console.error('Failed to approve sponsorship request:', err);
        this.actionError.set(apiErrorMessage(err));
      },
    });
  }

  private rejectRequest(id: number, reason: string) {
    this.actionError.set('');

    this.api.rejectSponsorship(id, reason).subscribe({
      next: () => {
        this.requests.reload();
      },
      error: (err) => {
        console.error('Failed to reject sponsorship request:', err);
        this.actionError.set(apiErrorMessage(err));
      },
    });
  }
}