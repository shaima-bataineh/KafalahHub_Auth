import { Component, inject, output, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { PasswordReset } from '../../../Core/Services/password-reset';
import { apiErrorMessage } from '../../../Core/Utils/api-error';

  /** Small box on the login page: the user enters his email and gets a reset link. */
@Component({
  selector: 'app-forgot-password-box',
  imports: [ReactiveFormsModule],
  templateUrl: './forgot-password-box.html',
  styleUrl: './forgot-password-box.css',
})
export class ForgotPasswordBox {
  private readonly passwordReset = inject(PasswordReset);

  /** The user wants to go back to the login form. */
  readonly back = output<void>(); //send 

  protected readonly form = inject(NonNullableFormBuilder).group({
    email: ['', [Validators.required, Validators.email]],
  });

  protected readonly loading = signal(false);
  protected readonly sent = signal(false);
  protected readonly error = signal('');

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.error.set('');

    this.passwordReset.forgotPassword({ email: this.form.getRawValue().email.trim() }).subscribe({
      next: () => {
        this.loading.set(false);
        this.sent.set(true);
      },
      error: (error: unknown) => {
        this.loading.set(false);
        this.error.set(apiErrorMessage(error));
      },
    });
  }
}