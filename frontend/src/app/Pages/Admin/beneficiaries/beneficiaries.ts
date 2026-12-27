import { Component,inject, OnInit, signal,computed } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { FormControl,ReactiveFormsModule } from '@angular/forms';
import { BeneficiaryService } from '../../../Core/Services/beneficiary';
import { Beneficiary } from '../../../Models/beneficiary';
import { DataTable, TableColumn } from '../../../Shared/Components/data-table/data-table';
import { BeneficiaryStatus } from '../../../Models/beneficiary-enums';

@Component({
  imports: [DataTable,ReactiveFormsModule, RouterLink],
  selector: 'app-beneficiaries',
  styleUrl: './beneficiaries.css',
  templateUrl: './beneficiaries.html',
})
export class Beneficiaries implements OnInit {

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

  ngOnInit(): void {
      console.log('Beneficiaries component loaded');

    this.loadBeneficiaries();

  }
  private readonly beneficiaryService =inject(BeneficiaryService);

  beneficiaries = signal<Beneficiary[]>([]);
// status change filter
  protected readonly selectedStatus = signal<BeneficiaryStatus | null>(null);
  protected readonly filtered = computed(() => {
  const term = this.query().trim().toLowerCase();

  return this.beneficiaries().filter(beneficiary =>
    beneficiary.fullName.toLowerCase().includes(term) ||
    beneficiary.city.toLowerCase().includes(term)
  );
});

 private loadBeneficiaries(status?: BeneficiaryStatus): void {
  this.beneficiaryService.getAll(status).subscribe({
    next: (data) => {
      this.beneficiaries.set(data);
    },
    error: (err) => {
      console.error('Error loading beneficiaries:', err);
    },
  });

  };
  
  onStatusChange(status: string): void {
  this.selectedStatus.set(
    status === '' ? null : status as BeneficiaryStatus
  );

  this.loadBeneficiaries(this.selectedStatus() ?? undefined);
}

 }

 




