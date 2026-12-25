import { Component, computed, inject, input, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth } from '../../Core/Services/auth';
import { NeedCategoryService } from '../../Core/Services/need-category';
import { PaymentService } from '../../Core/Services/Payments/payment-service';
import { apiErrorMessage } from '../../Core/Utils/api-error';
import { NeedCategory } from '../../Models/need-category';
import { Reveal } from '../../Shared/Directive/reveal';

@Component({
  selector: 'app-donate',
  imports: [Reveal, ReactiveFormsModule],
  templateUrl: './donate.html',
  styleUrl: './donate.css',
})
export class Donate {
  readonly category = input<string>();
  private readonly needCategoryService = inject(NeedCategoryService);
  protected readonly categories = signal<NeedCategory[]>([]);

  protected readonly selectedId = signal<number | null>(null);

  protected readonly selected = computed(() =>
    this.categories().find((c) => c.id === this.selectedId()) ?? null
  );

  constructor() {
    this.needCategoryService.getAll().subscribe({
      next: (data) => {
        this.categories.set(data);

        const categoryFromUrl = data.find(
          (c) => String(c.id) === this.category()
        );

        this.selectedId.set(categoryFromUrl?.id ?? data[0]?.id ?? null);
      },
      error: (err) => {
        console.error('Error loading need categories:', err);
      },
    });
  }
  readonly amount = new FormControl<number | null>(null, [
    Validators.required,
    Validators.min(10),
  ]);



  private readonly paymentService = inject(PaymentService);
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);

  protected readonly paymentLoading = signal(false);
  protected readonly paymentError = signal('');

  payNow() {
    const session = this.auth.snapshot();
    if (!session) {
      this.router.navigate(['/login'], { queryParams: { returnUrl: '/donate' } });
      return;
    }

    if (session.role !== 'Sponsor') {
      this.paymentError.set('Only Sponsor accounts can make donations.');
      return;
    }

    this.amount.markAsTouched();
    const needCategoryId = this.selectedId();
    const amountValue = this.amount.value;

    if (!needCategoryId || this.amount.invalid || amountValue === null) {
      return;
    }

    this.paymentError.set('');
    this.paymentLoading.set(true);

    this.paymentService
      .createCategoryDonation({ needCategoryId, amount: amountValue })
      .subscribe({
        next: (response) => {
          window.location.href = response.approvalUrl;
        },
        error: (error) => {
          this.paymentLoading.set(false);
          this.paymentError.set(apiErrorMessage(error));
        },
      });
   }
}
