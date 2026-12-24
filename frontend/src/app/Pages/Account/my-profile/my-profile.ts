import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Account } from '../../../Core/Services/account';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { initialsOf } from '../../../Core/Utils/initials';
import { roleLabelOf } from '../../../Core/Utils/role-label';
import { passwordsMatch } from '../../../Core/Validators/passwords-match';
import { UserRole } from '../../../Models/auth';
import { UserProfile } from '../../../Models/user';
import { PasswordInput } from '../../../Shared/Components/password-input/password-input';
import { PHONE_ERROR, phoneValidators } from '../../../Core/Validators/phone';

type Notice = { kind: 'success' | 'danger'; text: string } | null;

@Component({
  imports: [ReactiveFormsModule, PasswordInput],
  selector: 'app-my-profile',
  styleUrl: './my-profile.css',
  templateUrl: './my-profile.html',
})
export class MyProfile {
  private readonly account = inject(Account);
  private readonly fb = inject(FormBuilder).nonNullable;

  protected readonly profile = signal<UserProfile | null>(null);
  protected readonly loadError = signal('');
  protected readonly profileNotice = signal<Notice>(null);
  protected readonly passwordNotice = signal<Notice>(null);
  protected readonly savingProfile = signal(false);
  protected readonly savingPassword = signal(false);

  protected readonly phoneError = PHONE_ERROR;
  protected readonly initials = computed(() => initialsOf(this.profile()?.fullName ?? ''));
  protected readonly roleLabel = computed(() => {
    const role = this.profile()?.role as UserRole | undefined;
    return role ? roleLabelOf(role) : '';
  });

  protected readonly profileForm = this.fb.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    phoneNumber: ['', phoneValidators],
  });

  protected readonly passwordForm = this.fb.group(
    {
      currentPassword: ['', Validators.required],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirm: ['', Validators.required],
    },
    { validators: passwordsMatch },
  );

  constructor() {
    this.account.load().subscribe({
      next: (profile) => this.showProfile(profile),
      error: (error) => this.loadError.set(apiErrorMessage(error)),
    });
  }

  protected saveProfile(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }
    this.savingProfile.set(true);
    this.profileNotice.set(null);

    this.account.updateProfile(this.profileForm.getRawValue()).subscribe({
      next: (profile) => {
        this.showProfile(profile);
        this.savingProfile.set(false);
        this.profileNotice.set({ kind: 'success', text: 'Your profile was updated.' });
      },
      error: (error) => {
        this.savingProfile.set(false);
        this.profileNotice.set({ kind: 'danger', text: apiErrorMessage(error) });
      },
    });
  }

  protected changePassword(): void {
    if (this.passwordForm.invalid) {
      this.passwordForm.markAllAsTouched();
      return;
    }
    const { currentPassword, password } = this.passwordForm.getRawValue();
    this.savingPassword.set(true);
    this.passwordNotice.set(null);

    this.account.changePassword({ currentPassword, newPassword: password }).subscribe({
      next: () => {
        this.savingPassword.set(false);
        this.passwordForm.reset();
        this.passwordNotice.set({ kind: 'success', text: 'Your password was changed.' });
      },
      error: (error) => {
        this.savingPassword.set(false);
        this.passwordNotice.set({ kind: 'danger', text: apiErrorMessage(error) });
      },
    });
  }

  private showProfile(profile: UserProfile): void {
    this.profile.set(profile);
    this.profileForm.reset({ fullName: profile.fullName, phoneNumber: profile.phoneNumber });
  }
}