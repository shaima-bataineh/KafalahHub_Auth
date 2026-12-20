import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import {
  AbstractControl,
  NonNullableFormBuilder,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Registration } from '../../Core/Services/registration';
import { apiErrorMessage } from '../../Core/Utils/api-error';
import { passwordsMatch } from '../../Core/Validators/passwords-match';
import { Brand } from '../../Shared/Components/brand/brand';
import { PasswordInput } from '../../Shared/Components/password-input/password-input';

/** Digits with an optional leading + (the API does the full phone check). */
const PHONE_PATTERN = /^\+?[0-9\s-]{8,16}$/;

@Component({
  selector: 'app-register',
  imports: [RouterLink, ReactiveFormsModule, Brand, PasswordInput],
  templateUrl: './register.html',
  host: { class: 'public-site' },
  styleUrl: './register.css',
})
export class Register {
  private readonly registration = inject(Registration);
  private readonly router = inject(Router);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly titles = [
    'Please fill in your details',
    'Choose a password',
    'Check and create your account',
  ];
  protected readonly step = signal(0);
  protected readonly loading = signal(false);
  protected readonly error = signal('');

  protected readonly form = this.fb.group({
    account: this.fb.group({
      fullName: ['', [Validators.required, Validators.maxLength(100)]],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: ['', [Validators.required, Validators.pattern(PHONE_PATTERN)]],
    }),
    security: this.fb.group(
      {
        password: ['', [Validators.required, Validators.minLength(8)]],
        confirm: ['', Validators.required],
      },
      { validators: passwordsMatch },
    ),
    review: this.fb.group({
      terms: [false, Validators.requiredTrue],
    }),
  });

  private readonly stepGroups: AbstractControl[] = [
    this.form.controls.account,
    this.form.controls.security,
    this.form.controls.review,
  ];

  protected readonly isLastStep = computed(() => this.step() === this.titles.length - 1);

  /** The password as dots, for the review step. */
  protected maskedPassword(): string {
    return '•'.repeat(this.form.controls.security.controls.password.value.length);
  }

  /** Next step, or send the form when the last step is valid. */
  protected advance(): void {
    const group = this.stepGroups[this.step()];
    if (group.invalid) {
      group.markAllAsTouched();
      return;
    }
    if (this.isLastStep()) {
      this.submit();
    } else {
      this.step.update((current) => current + 1);
    }
  }

  protected back(): void {
    this.error.set('');
    this.step.update((current) => current - 1);
  }

  private submit(): void {
    const { account, security } = this.form.getRawValue();
    this.loading.set(true);
    this.error.set('');

    this.registration
      .register({
        fullName: account.fullName.trim(),
        email: account.email.trim(),
        phoneNumber: account.phoneNumber.trim(),
        password: security.password,
      })
      .subscribe({
        next: () => this.router.navigate(['/login'], { queryParams: { registered: 1 } }),
        error: (error: unknown) => {
          this.loading.set(false);
          const emailTaken = error instanceof HttpErrorResponse && error.status === 409;
          if (emailTaken) this.step.set(0);
          this.error.set(
            emailTaken ? 'An account with this email already exists.' : apiErrorMessage(error),
          );
        },
      });
  }
}