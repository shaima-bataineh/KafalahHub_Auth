import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute,Router } from '@angular/router';
import { map } from 'rxjs';
import { BeneficiaryService } from '../../../../Core/Services/beneficiary';
import { NeedCategoryService } from '../../../../Core/Services/need-category';
import { NeedCategory } from '../../../../Models/need-category';

@Component({
  selector: 'app-beneficiary-form',
  imports: [ReactiveFormsModule],
  templateUrl: './beneficiary-form.html',
  styleUrl: './beneficiary-form.css',
})
export class BeneficiaryForm implements OnInit {

  private readonly fb = inject(FormBuilder);
  private readonly beneficiaryService = inject(BeneficiaryService);
  private readonly needCategoryService = inject(NeedCategoryService);

  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  // change true--> editmode or false--> create
  protected readonly isEditMode = signal(false);
  protected readonly beneficiaryId = signal<number | null>(null);

  protected readonly categories = signal<NeedCategory[]>([]);
  protected selectedPhoto: File | null = null;
  protected photoPreview = signal<string | null>(null);
  protected isSubmitting = signal(false);
  protected errorMessage = signal('');

    
  protected readonly beneficiaryForm = this.fb.group({
    fullName: ['', Validators.required],
    firstName: ['', Validators.required],
    dateOfBirth: ['', Validators.required],
    gender: [null as number | null, Validators.required],
    city: ['', Validators.required],
    guardianName: ['', Validators.required],
    guardianPhone: ['', Validators.required],
    schoolGrade: ['', Validators.required],
    story: ['', Validators.required],
    monthlyNeed: [null as number | null, [Validators.required, Validators.min(1)]],
    needCategoryIds: [[] as number[], Validators.required],
  });

  ngOnInit(): void {
  this.loadCategories();

  const id = this.route.snapshot.paramMap.get('id');

  if (id) {
    this.beneficiaryId.set(Number(id));
    this.isEditMode.set(true);
    this.loadBeneficiary(Number(id));
  }
}

  private loadCategories(): void {
    this.needCategoryService.getAll().subscribe({
      next: (data) => this.categories.set(data),
      error: (err) => console.error('Error loading categories:', err),
    });
  }

  private loadBeneficiary(id: number): void {
  this.beneficiaryService.getById(id).subscribe({
    next: (data) => {
      this.beneficiaryForm.patchValue({
        fullName: data.fullName,
        firstName: data.firstName,
        dateOfBirth: data.dateOfBirth,
        gender: data.gender,
        city: data.city,
        guardianName: data.guardianName,
        guardianPhone: data.guardianPhone,
        schoolGrade: data.schoolGrade,
        story: data.story,
        monthlyNeed: data.monthlyNeed,
        needCategoryIds: data.needCategoryIds,
      });
    },
    error: (err) => {
      console.error('Error loading beneficiary:', err);
      this.errorMessage.set('Failed to load beneficiary data.');
    },
  });
}
  // back to page beneficiary table 
  goBack(): void {
  this.router.navigate(['/admin/beneficiaries']);
}

toggleCategory(id: number, event: Event): void {
  const checked = (event.target as HTMLInputElement).checked;
  const currentIds = this.beneficiaryForm.controls.needCategoryIds.value ?? [];

  const updatedIds = checked
    ? [...currentIds, id]
    : currentIds.filter(categoryId => categoryId !== id);

  this.beneficiaryForm.controls.needCategoryIds.setValue(updatedIds);
}

// method choose photo
onPhotoSelected(event: Event): void {
  const input = event.target as HTMLInputElement;
  const file = input.files?.[0];

  if (!file) return;

  this.errorMessage.set('');

  const allowedTypes = ['image/jpeg', 'image/png', 'image/webp'];

  if (!allowedTypes.includes(file.type)) {
    this.errorMessage.set('Please select a JPG, PNG, or WEBP image.');
    input.value = '';
    return;
  }

  if (file.size > 5 * 1024 * 1024) {
    this.errorMessage.set('Image size must not exceed 5 MB.');
    input.value = '';
    return;
  }

  this.selectedPhoto = file;
  this.photoPreview.set(URL.createObjectURL(file));
}

// method saving
onSubmit(): void {
  if (this.beneficiaryForm.invalid) {
    this.beneficiaryForm.markAllAsTouched();
    return;
  }

  const formValue = this.beneficiaryForm.getRawValue();

  const request = {
    fullName: formValue.fullName!,
    firstName: formValue.firstName!,
    dateOfBirth: formValue.dateOfBirth!,
    gender: formValue.gender!,
    city: formValue.city!,
    guardianName: formValue.guardianName!,
    guardianPhone: formValue.guardianPhone!,
    schoolGrade: formValue.schoolGrade!,
    story: formValue.story!,
    monthlyNeed: formValue.monthlyNeed!,
    needCategoryIds: formValue.needCategoryIds!,
  };

  this.isSubmitting.set(true);
  this.errorMessage.set('');

  const photo = this.selectedPhoto ?? undefined;

const request$ = this.isEditMode()
  ? this.beneficiaryService.update(
      this.beneficiaryId()!,
      request,
      photo
    )
  : this.beneficiaryService.create(request, photo).pipe(
      map(() => undefined)
    );
request$.subscribe({
 next: () => {
  if (this.isEditMode()) {
    const rolePath = this.router.url.startsWith('/admin')
      ? '/admin'
      : '/staff';

    this.router.navigate([
      `${rolePath}/beneficiaries`,
      this.beneficiaryId(),
    ], {
      queryParams: { updated: true },
    });

  } else {
    const rolePath = this.router.url.startsWith('/admin')
      ? '/admin'
      : '/staff';

    this.router.navigate([`${rolePath}/beneficiaries`]);
  }
},
  error: (err) => {
    console.error('Error saving beneficiary:', err);

    this.errorMessage.set(
      err.error?.message || 'Failed to save beneficiary. Please try again.'
    );

    this.isSubmitting.set(false);
  },
});
}
}