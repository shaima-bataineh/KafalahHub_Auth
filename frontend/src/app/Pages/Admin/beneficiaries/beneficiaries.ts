
import { Component, inject, OnInit, signal, computed } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatDialog } from '@angular/material/dialog';

import { BeneficiaryService } from '../../../Core/Services/beneficiary';
import { Beneficiary } from '../../../Models/beneficiary';
import { DataTable, TableColumn } from '../../../Shared/Components/data-table/data-table';
import { BeneficiaryStatus } from '../../../Models/beneficiary-enums';
import { BeneficiaryForm } from './beneficiary-form/beneficiary-form';

@Component({
  imports: [DataTable, ReactiveFormsModule],
  selector: 'app-beneficiaries',
  styleUrl: './beneficiaries.css',
  templateUrl: './beneficiaries.html',
})
export class Beneficiaries implements OnInit {

  private readonly beneficiaryService = inject(BeneficiaryService);
  private readonly dialog = inject(MatDialog);

  columns: TableColumn[] = [
    { key: 'fullName', label: 'Full Name' },
    { key: 'city', label: 'City' },
    { key: 'gender', label: 'Gender' },
    { key: 'dateOfBirth', label: 'Date of Birth' },
    { key: 'monthlyNeed', label: 'Monthly Need' },
    { key: 'status', label: 'Status' },
  ];

  protected readonly search = new FormControl('', { nonNullable: true });
  private readonly query = toSignal(this.search.valueChanges, { initialValue: '' });

  beneficiaries = signal<Beneficiary[]>([]);

  protected readonly selectedStatus = signal<BeneficiaryStatus | null>(null);

  protected readonly filtered = computed(() => {
    const term = this.query().trim().toLowerCase();

    return this.beneficiaries().filter(beneficiary =>
      beneficiary.fullName.toLowerCase().includes(term) ||
      beneficiary.city.toLowerCase().includes(term)
    );
  });

  ngOnInit(): void {
    this.loadBeneficiaries();
  }

  private loadBeneficiaries(status?: BeneficiaryStatus): void {
    this.beneficiaryService.getAll(status).subscribe({
      next: (data) => this.beneficiaries.set(data),
      error: (err) => console.error('Error loading beneficiaries:', err),
    });
  }

  onStatusChange(status: string): void {
    this.selectedStatus.set(
      status === '' ? null : status as BeneficiaryStatus
    );

    this.loadBeneficiaries(this.selectedStatus() ?? undefined);
  }

  openBeneficiaryDialog(mode: 'create' | 'edit', id?: number): void {
    const dialogRef = this.dialog.open(BeneficiaryForm, {
  width: '700px',
  maxWidth: '90vw',
  maxHeight: '80vh',
  autoFocus: false,
  panelClass: 'beneficiary-dialog-panel',
  data: { mode: 'create' },
});

    dialogRef.afterClosed().subscribe(result => {
      if (result === true) {
        this.loadBeneficiaries(this.selectedStatus() ?? undefined);
      }
    });
  }

}
