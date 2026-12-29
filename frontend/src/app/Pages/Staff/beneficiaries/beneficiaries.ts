import { Component, inject, computed, signal, OnInit } from '@angular/core';
import { RouterLink,Router } from '@angular/router';
import { ReactiveFormsModule, FormControl } from '@angular/forms';
import { toSignal } from '@angular/core/rxjs-interop';
import { BeneficiaryService } from '../../../Core/Services/beneficiary';
import { Beneficiary } from '../../../Models/beneficiary';
import { BeneficiaryStatus } from '../../../Models/beneficiary-enums';
import { Jod } from '../../../Shared/Pipes/jod';
import { MatDialog } from '@angular/material/dialog';
import { BeneficiaryForm } from '../../Admin/beneficiaries/beneficiary-form/beneficiary-form';

@Component({
  selector: 'app-beneficiaries',
  imports: [RouterLink, Jod, ReactiveFormsModule],
  templateUrl: './beneficiaries.html',
  styleUrl: './beneficiaries.css',
})
export class Beneficiaries implements OnInit {
  private readonly beneficiaryService = inject(BeneficiaryService);
  private readonly dialog = inject(MatDialog);

  protected readonly search = new FormControl('', { nonNullable: true });
  private readonly query = toSignal(this.search.valueChanges, { initialValue: '' });

  private readonly children = signal<Beneficiary[]>([]);
  protected readonly isLoading =signal(true);
  protected readonly hasError = signal(false);
//---
  protected readonly selectedStatus = signal<BeneficiaryStatus | null>(null);

  ngOnInit(): void {
  this.loadBeneficiaries();
}

protected openCreateDialog(): void {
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
      this.loadBeneficiaries();
    }
  });
}
private loadBeneficiaries(): void {
  this.isLoading.set(true);
  this.hasError.set(false);

  this.beneficiaryService.getAll(this.selectedStatus() ?? undefined).subscribe({
    next: (data) => {
      this.children.set(data);
      this.isLoading.set(false);
    },
    error: (err) => {
      console.error('Error loading beneficiaries:', err);
      this.hasError.set(true);
      this.isLoading.set(false);
    },
  });
}

protected onStatusChange(status: string): void {
  this.selectedStatus.set(
    status === '' ? null : status as BeneficiaryStatus
  );

  this.loadBeneficiaries();
}

  protected readonly filtered = computed(() => {
    const term = this.query().trim().toLowerCase();

    return this.children().filter(
      (child) =>
        child.fullName.toLowerCase().includes(term) ||
        child.city.toLowerCase().includes(term),
    );
  });

protected calculateAge(dateOfBirth: string):number{
  const today = new Date();
  const birthDate = new Date(dateOfBirth); // convert text from API--> Date

  let age = today.getFullYear() - birthDate.getFullYear();

  // to verify passed birthday --
  const hasBirthdayPassd =
  today.getMonth() >birthDate.getMonth()||
  (today.getMonth() === birthDate.getMonth() &&
today.getDate() >= birthDate.getDate());

if(!hasBirthdayPassd){
  age--;
}

return age;
}

protected getStatusName(status: BeneficiaryStatus): string {
  return typeof status === 'number'
    ? BeneficiaryStatus[status]
    : status;
}
}