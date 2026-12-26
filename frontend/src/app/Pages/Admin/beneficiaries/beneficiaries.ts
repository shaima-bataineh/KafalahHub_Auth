import { Component,inject, OnInit, signal,computed } from '@angular/core';
import { Router } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl,ReactiveFormsModule } from '@angular/forms';
import { BeneficiaryService } from '../../../Core/Services/beneficiary';
import { Beneficiary } from '../../../Models/beneficiary';
import { DataTable, TableColumn } from '../../../Shared/Components/data-table/data-table';
import { BeneficiaryStatus } from '../../../Models/beneficiary-enums';
import { FormBuilder, Validators } from '@angular/forms';
import { NeedCategoryService } from '../../../Core/Services/need-category';
import { NeedCategory } from '../../../Models/need-category';
@Component({
  imports: [DataTable,ReactiveFormsModule],
  selector: 'app-beneficiaries',
  styleUrl: './beneficiaries.css',
  templateUrl: './beneficiaries.html',
})
export class Beneficiaries implements OnInit {

  columns: TableColumn[] = [
  { key: 'id', label: 'ID' },
  { key: 'fullName', label: 'Full Name' },
  { key: 'city', label: 'City' },
  { key: 'gender', label: 'Gender' },
  { key: 'dateOfBirth', label: 'Date of Birth' },
  { key: 'monthlyNeed', label: 'Monthly Need' },
  { key: 'status', label: 'Status' },
];

  protected readonly search = new FormControl('', { nonNullable: true });
  private readonly query = toSignal(this.search.valueChanges, { initialValue: '' });

  // create route 
  private readonly router = inject(Router);

goToCreate(): void {
  this.router.navigate(['/admin/beneficiaries/create']);
}

  ngOnInit(): void {
      console.log('Beneficiaries component loaded');

    this.loadBeneficiaries();

  }
  private readonly beneficiaryService =inject(BeneficiaryService);

  beneficiaries = signal<Beneficiary[]>([]);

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
  
  onStatusChange(event: Event): void {
  const value = (event.target as HTMLSelectElement).value;

  if (value === '') {
    this.loadBeneficiaries();
    return;
  }

  const status = Number(value);

  if (status in BeneficiaryStatus) {
    this.loadBeneficiaries(status as BeneficiaryStatus);
  }
}

 }

 




