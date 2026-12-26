import { CurrencyPipe } from '@angular/common';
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
import { DisbursementService } from '../../../Core/Services/Disbursements/disbursement-service';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { DisbursementDto, DisbursementFundingSource } from '../../../Models/disbursement';
import { PaginationControls } from '../../../Shared/Components/pagination-controls/pagination-controls';
import { Pagination } from '../../../Shared/Directive/pagination';
import { DisbursmentForm } from './disbursment-form/disbursment-form';
import { NeedCategoryService } from '../../../Core/Services/need-category';
@Component({
  imports: [
    PaginationControls,
    CurrencyPipe,
    FormsModule,
    MatButtonModule,
    MatDialogActions,
    MatDialogContent,
    MatDialogTitle,
    MatDialogClose,
  ],
  selector: 'app-disbursements',
  styleUrl: './disbursements.css',
  templateUrl: './disbursements.html',
})
export class Disbursements extends Pagination<DisbursementDto> {

  private disbursementService = inject(DisbursementService)
  private needCategoryService = inject(NeedCategoryService);

  private route = inject(ActivatedRoute);
  private router = inject(Router);
  status: string = this.route.snapshot.queryParamMap.get('status') || 'Requested';
  private auth = inject(Auth);
  isAdmin = computed(() => this.auth.session()?.role === 'Admin');
  isCaseOfficer = computed(() => this.auth.session()?.role === 'CaseOfficer');
  readonly dialog = inject(MatDialog);
  selectedFundingSource: DisbursementFundingSource = 'Sponsorship';
  rejectReason = '';
  actionError = signal('');

  getData(page: number, size: number) {
    return this.disbursementService.getDisbursements(page, size, this.status);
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
  goToDetails(id: number) {


    // this.router.navigateByUrl(`/admin/disbursements/${id}`)
    this.router.navigate([id], { relativeTo: this.route });
  }


  filterByStatus(selectedStauts: string) {
    this.status = selectedStauts;
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: selectedStauts ? { status: selectedStauts } : {},
    });
    this.currentPage.set(1);
    this.loadItem();
  }

  confirmApproveDisbursement(id: number, template: TemplateRef<unknown>) {
    this.selectedFundingSource = 'Sponsorship';
    const dialogRef = this.dialog.open(template, { width: '420px' });
    dialogRef.afterClosed().subscribe((result) => {
      if (result === true) {
        this.approveDisbursement(id);
      }
    });
  }

  approveDisbursement(id: number) {
    this.actionError.set('');
    this.disbursementService
      .approveDisbursement(id, { fundingSource: this.selectedFundingSource })
      .subscribe({
        next: () => {
          this.loadItem();
        },
        error: (err) => {
          console.error('Failed to approve disbursement:', err);
          this.actionError.set(apiErrorMessage(err));
        },
      });
  }

  confirmRejectDisbursement(id: number, template: TemplateRef<unknown>) {
    this.rejectReason = '';
    const dialogRef = this.dialog.open(template, { width: '420px' });
    dialogRef.afterClosed().subscribe((result) => {
      if (result === true && this.rejectReason.trim()) {
        this.rejectDisbursement(id);
      }
    });
  }

  rejectDisbursement(id: number) {
    this.actionError.set('');
    this.disbursementService
      .rejectDisbursement(id, { reason: this.rejectReason.trim() })
      .subscribe({
        next: () => {
          this.loadItem();
        },
        error: (err) => {
          console.error('Failed to reject disbursement:', err);
          this.actionError.set(apiErrorMessage(err));
        },
      });
  }

  confirmMarkAsPaid(id: number, template: TemplateRef<unknown>) {
    const dialogRef = this.dialog.open(template, { width: '420px' });
    dialogRef.afterClosed().subscribe((result) => {
      if (result === true) {
        this.markAsPaid(id);
      }
    });
  }

  markAsPaid(id: number) {
    this.actionError.set('');
    this.disbursementService.markAsPaid(id).subscribe({
      next: () => {
        this.loadItem();
      },
      error: (err) => {
        console.error('Failed to mark disbursement as paid:', err);
        this.actionError.set(apiErrorMessage(err));
      },
    });
  }

  confirmDeleteDisbursement(id: number, template: TemplateRef<unknown>) {
    const dialogRef = this.dialog.open(template, { width: '420px' });
    dialogRef.afterClosed().subscribe((result) => {
      if (result === true) {
        this.deleteDisbursement(id);
      }
    });
  }

  deleteDisbursement(id: number) {
    this.actionError.set('');
    this.disbursementService.deleteDisbursement(id).subscribe({
      next: () => {
        if (this.items().length === 1 && this.currentPage() > 1) {
          this.currentPage.update((page) => page - 1);
        }
        this.loadItem();
      },
      error: (err) => {
        console.error('Failed to delete disbursement:', err);
        this.actionError.set(apiErrorMessage(err));
      },
    });
  }
  openDialog() {
    const dialogRef = this.dialog.open(DisbursmentForm, { width: '500px', data: { mode: 'create' } });


    dialogRef.afterClosed().subscribe((result) => {
      if (result == true) this.loadItem();
    });
  }
  openUpdateDiloge(id: number) {
    const dialogRef = this.dialog.open(DisbursmentForm, {
      width: '500px',
      data: { mode: 'edit', id: id },
    });
    dialogRef.afterClosed().subscribe((result) => {
      if (result == true) this.loadItem();
    });
  }

}
