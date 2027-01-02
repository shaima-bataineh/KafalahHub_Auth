import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Auth } from '../../Core/Services/auth';
import { apiErrorMessage } from '../../Core/Utils/api-error';
import { homeRouteFor } from '../../Core/Utils/home-route';
import { UserRole } from '../../Models/auth';
import { ForgotPasswordBox } from '../../Shared/Components/forgot-password-box/forgot-password-box';
import { PasswordInput } from '../../Shared/Components/password-input/password-input';
import { Reveal } from '../../Shared/Directive/reveal';

@Component({
  selector: 'app-login',
  imports: [Reveal, RouterLink, ReactiveFormsModule, PasswordInput, ForgotPasswordBox],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly form = inject(NonNullableFormBuilder).group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });

  protected readonly loading = signal(false);
  protected readonly error = signal('');

  // Messages other pages send through the address (?registered=1, ?expired=1)
  protected readonly justRegistered = this.route.snapshot.queryParamMap.has('registered');
  protected readonly sessionExpired = this.route.snapshot.queryParamMap.has('expired');

  // The forgot password box replaces the form (?forgot=1 opens it straight away)
  protected readonly forgotOpen = signal(this.route.snapshot.queryParamMap.has('forgot'));

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.error.set('');

    this.auth.login(this.form.getRawValue()).subscribe({
      next: (session) => this.router.navigateByUrl(this.destinationFor(session.role)),
      error: (error: unknown) => {
        this.loading.set(false);
        this.error.set(
          error instanceof HttpErrorResponse && error.status === 401
            ? 'Invalid email or password'
            : apiErrorMessage(error),
        );
      },
    });
  }

  /** The page the user wanted before login, or the home page of their role. */
  private destinationFor(role: UserRole): string {
    const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
    const isInternal = !!returnUrl && returnUrl.startsWith('/') && !returnUrl.startsWith('//');
    return isInternal ? returnUrl : homeRouteFor(role);
  }
}