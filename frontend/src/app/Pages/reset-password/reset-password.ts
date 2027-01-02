import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { PasswordReset } from '../../Core/Services/password-reset';
import { apiErrorMessage } from '../../Core/Utils/api-error';
import { passwordsMatch } from '../../Core/Validators/passwords-match';
import { PasswordInput } from '../../Shared/Components/password-input/password-input';
import { Reveal } from '../../Shared/Directive/reveal';

/** Opened from the link in the email: /reset-password?token=... */
@Component({
  selector: 'app-reset-password',
  imports: [Reveal, RouterLink, ReactiveFormsModule, PasswordInput],
  templateUrl: './reset-password.html',
  styleUrl: './reset-password.css',
})
export class ResetPassword {
  private readonly passwordReset = inject(PasswordReset);
  private readonly route = inject(ActivatedRoute);

  protected readonly token = this.route.snapshot.queryParamMap.get('token') ?? '';

  protected readonly form = inject(NonNullableFormBuilder).group(
    {
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirm: ['', Validators.required],
    },
    { validators: passwordsMatch },
  );

  protected readonly loading = signal(false);
  protected readonly done = signal(false);
  protected readonly error = signal('');

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.error.set('');

    const values = this.form.getRawValue();

    this.passwordReset
      .resetPassword({
        token: this.token,
        newPassword: values.password,
        confirmPassword: values.confirm,
      })
      .subscribe({
        next: () => {
          this.loading.set(false);
          this.done.set(true);
        },
        error: (error: unknown) => {
          this.loading.set(false);
          this.error.set(apiErrorMessage(error));
        },
      });
  }
}