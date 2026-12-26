import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { finalize } from 'rxjs';
import { DisbursementService } from '../../../../Core/Services/Disbursements/disbursement-service';
import { apiErrorMessage } from '../../../../Core/Utils/api-error';
import {
  BeneficiaryLookupDto,
  CreateDisbursementDto,
  UpdateDisbursementDto,
} from '../../../../Models/disbursement';

import { ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { NeedCategoryService } from '../../../../Core/Services/need-category';
import { NeedCategory } from '../../../../Models/need-category';

@Component({
  imports: [ReactiveFormsModule,
    MatButtonModule,
    MatDialogModule,
    MatSelectModule,
    MatFormFieldModule],
  selector: 'app-disbursment-form',
  styleUrl: './disbursment-form.css',
  templateUrl: './disbursment-form.html',
})
export class DisbursmentForm implements OnInit {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<DisbursmentForm>, { optional: true });
  private disbursementService = inject(DisbursementService);
  // TODO: بدّل استدعاءات الـ lookup هون بعد ما شذى تنشئ ملفات BeneficiariesService و NeedCategoriesService
  // private benService = inject(BeneficiariesService);
  private needCategoryService = inject(NeedCategoryService);

  beneficiaries = signal<BeneficiaryLookupDto[]>([]);
  needCategories = signal<NeedCategory[]>([]);
  submitting = signal(false);
  submitError = signal('');

  data = inject<{
    mode: 'create' | 'edit';
    id?: number;
  }>(MAT_DIALOG_DATA, { optional: true });

  isEdit = this.data?.mode === 'edit';

  form = this.fb.nonNullable.group({
    Amount: [0, [Validators.required, Validators.min(1)]],
    Description: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(1000)]],
    BeneficiaryId: [0, [Validators.required, Validators.min(1)]],
    NeedCategoryId: [0, [Validators.required, Validators.min(1)]],
    Invoice: [null as File | null, this.isEdit ? [] : [Validators.required]],
  });

  ngOnInit(): void {
    this.loadBeneficiaries();
    this.loadNeedCategories();

    if (this.isEdit && this.data?.id) {
      this.loadDisbursementForEdit(this.data.id);
    }
  }

  loadDisbursementForEdit(id: number) {
    this.disbursementService.getDisbursementById(id).subscribe({
      next: (item) => {
        this.form.patchValue({
          Amount: item.amount,
          Description: item.description,
          BeneficiaryId: item.beneficiaryId,
          NeedCategoryId: item.needCategoryId,
        });
      },
      error: (error) => {
        console.error(error);
        this.submitError.set(apiErrorMessage(error));
      },
    });
  }

  loadBeneficiaries() {
    this.disbursementService.getBeneficiariesLookup().subscribe({
      next: (response) => {
        this.beneficiaries.set(response);
        console.log(response);
      },
      error: (error) => {
        console.log(error);
      },
    });
  }

  loadNeedCategories() {
    this.needCategoryService.getAll().subscribe({
      next: (response) => {
        this.needCategories.set(response);
        console.log(response);
      },
      error: (error) => {
        console.log(error);
      },
    });
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;
    this.form.controls.Invoice.setValue(file);
    this.form.controls.Invoice.markAsTouched();
  }

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const formValue = this.form.getRawValue();
    this.submitError.set('');

    if (this.isEdit) {
      if (this.data?.id == undefined) {
        return;
      }

      const disbursement: UpdateDisbursementDto = {
        beneficiaryId: formValue.BeneficiaryId,
        needCategoryId: formValue.NeedCategoryId,
        amount: formValue.Amount,
        description: formValue.Description,
        invoice: formValue.Invoice,
      };

      this.submitting.set(true);
      this.disbursementService
        .updateDisbursement(this.data.id, disbursement)
        .pipe(finalize(() => this.submitting.set(false)))
        .subscribe({
          next: (response) => {
            console.log('Updated disbursement:', response);
            this.dialogRef?.close(true);
          },
          error: (err) => {
            console.error('Failed to update disbursement:', err);
            this.submitError.set(apiErrorMessage(err));
          },
        });
    } else {
      if (!formValue.Invoice) {
        this.form.controls.Invoice.markAsTouched();
        return;
      }

      const disbursement: CreateDisbursementDto = {
        beneficiaryId: formValue.BeneficiaryId,
        needCategoryId: formValue.NeedCategoryId,
        amount: formValue.Amount,
        description: formValue.Description,
        invoice: formValue.Invoice,
      };

      this.submitting.set(true);
      this.disbursementService
        .createDisbursement(disbursement)
        .pipe(finalize(() => this.submitting.set(false)))
        .subscribe({
          next: (response) => {
            console.log('Created disbursement:', response);
            this.form.reset();
            this.dialogRef?.close(true);
          },
          error: (err) => {
            console.error('Failed to create disbursement:', err);
            this.submitError.set(apiErrorMessage(err));
          },
        });
    }
  }
}
