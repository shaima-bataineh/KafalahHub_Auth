import { HttpErrorResponse } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { rxResource, takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable, debounceTime } from 'rxjs';
import { Profile } from '../../../Core/Services/profile';
import { UserAdmin } from '../../../Core/Services/user-admin';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { initialsOf } from '../../../Core/Utils/initials';
import { roleLabelOf } from '../../../Core/Utils/role-label';
import { PHONE_ERROR, phoneValidators } from '../../../Core/Validators/phone';
import { StaffRole, UserListItem, UserQuery } from '../../../Models/user';
import { PasswordInput } from '../../../Shared/Components/password-input/password-input';

const PAGE_SIZE = 10;

@Component({
  imports: [DatePipe, ReactiveFormsModule, PasswordInput],
  selector: 'app-users',
  styleUrl: './users.css',
  templateUrl: './users.html',
})
export class Users {
  private readonly api = inject(UserAdmin);
  private readonly me = inject(Profile).current;

  protected readonly filters = new FormGroup({
    search: new FormControl('', { nonNullable: true }),
    roleId: new FormControl('', { nonNullable: true }),
    status: new FormControl<'all' | 'active' | 'inactive'>('all', { nonNullable: true }),
  });

  protected readonly addForm = new FormGroup({
    fullName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(100)],
    }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.email, Validators.maxLength(200)],
    }),
    phoneNumber: new FormControl('', { nonNullable: true, validators: phoneValidators }),
    password: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(8)],
    }),
    role: new FormControl<StaffRole>('CaseOfficer', { nonNullable: true }),
  });

  private readonly query = signal<UserQuery>({ page: 1, pageSize: PAGE_SIZE });

  protected readonly users = rxResource({
    params: () => this.query(),
    stream: ({ params }) => this.api.search(params),
  });
  protected readonly roles = rxResource({ stream: () => this.api.roles() });

  protected readonly adding = signal(false);
  protected readonly saving = signal(false);
  protected readonly formError = signal('');
  protected readonly notice = signal('');
  protected readonly actionError = signal('');
  protected readonly busyId = signal<number | null>(null);
  protected readonly confirmingId = signal<number | null>(null);

  protected readonly roleOptions = computed(() => (this.roles.hasValue() ? this.roles.value() : []));
  protected readonly range = computed(() => {
    const result = this.users.hasValue() ? this.users.value() : null;
    if (!result || result.items.length === 0) return '';
    const from = (result.pageNumber - 1) * result.pageSize + 1;
    return `${from}–${from + result.items.length - 1} of ${result.totalCount}`;
  });

  protected readonly errorMessage = apiErrorMessage;
  protected readonly initialsOf = initialsOf;
  protected readonly roleLabelOf = roleLabelOf;
  protected readonly phoneError = PHONE_ERROR;

  constructor() {
    this.filters.valueChanges
      .pipe(debounceTime(300), takeUntilDestroyed())
      .subscribe(() => this.applyFilters());
  }

  protected isMe(user: UserListItem): boolean {
    return this.me()?.id === user.id;
  }

  protected goTo(page: number): void {
    this.query.update((query) => ({ ...query, page }));
  }

  protected openForm(): void {
    this.notice.set('');
    this.adding.set(true);
  }

  protected closeForm(): void {
    this.adding.set(false);
    this.formError.set('');
    this.addForm.reset({ role: 'CaseOfficer' });
  }

  protected create(): void {
    if (this.addForm.invalid) {
      this.addForm.markAllAsTouched();
      return;
    }
    this.saving.set(true);
    this.formError.set('');
    const value = this.addForm.getRawValue();

    this.api
      .create({ ...value, fullName: value.fullName.trim(), email: value.email.trim() })
      .subscribe({
        next: (user) => {
          this.saving.set(false);
          this.closeForm();
          this.notice.set(
            `Account created for ${user.email}. Share the password with them privately. They can change it in My profile.`,
          );
          this.users.reload();
        },
        error: (error) => {
          this.saving.set(false);
          if (error instanceof HttpErrorResponse && error.status === 409) {
            this.addForm.controls.email.setErrors({ taken: true });
            this.addForm.controls.email.markAsTouched();
          } else {
            this.formError.set(apiErrorMessage(error));
          }
        },
      });
  }

  protected changeRole(user: UserListItem, select: HTMLSelectElement): void {
    if (select.value === user.role) return;
    this.run(this.api.assignRole(user.id, select.value), user.id, () => {
      select.value = user.role;
    });
  }

  protected toggle(user: UserListItem): void {
    if (user.isActive) {
      this.confirmingId.set(user.id);
    } else {
      this.run(this.api.setActive(user.id, true), user.id);
    }
  }

  protected confirmDeactivate(user: UserListItem): void {
    this.confirmingId.set(null);
    this.run(this.api.setActive(user.id, false), user.id);
  }

  protected cancelConfirm(): void {
    this.confirmingId.set(null);
  }

  private run(request: Observable<unknown>, id: number, onError?: () => void): void {
    this.busyId.set(id);
    this.actionError.set('');
    request.subscribe({
      next: () => {
        this.busyId.set(null);
        this.users.reload();
      },
      error: (error) => {
        this.busyId.set(null);
        this.actionError.set(apiErrorMessage(error));
        onError?.();
      },
    });
  }

  private applyFilters(): void {
    const { search, roleId, status } = this.filters.getRawValue();
    this.query.set({
      page: 1,
      pageSize: PAGE_SIZE,
      search: search.trim() || undefined,
      roleId: roleId ? Number(roleId) : undefined,
      isActive: status === 'all' ? undefined : status === 'active',
    });
  }
}