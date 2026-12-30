import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { rxResource, takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { debounceTime, map } from 'rxjs';
import { AuditLogService } from '../../../Core/Services/audit-log';
import { UserAdmin } from '../../../Core/Services/user-admin';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { auditActionLabel, auditToneOf } from '../../../Core/Utils/audit-action';
import { initialsOf } from '../../../Core/Utils/initials';
import { AuditLogQuery } from '../../../Models/audit-log';

const PAGE_SIZE = 10;
const MAX_USERS = 50;

@Component({
  imports: [DatePipe, ReactiveFormsModule],
  selector: 'app-audit-log',
  styleUrl: './audit-log.css',
  templateUrl: './audit-log.html',
})
export class AuditLog {
  private readonly api = inject(AuditLogService);
  private readonly users = inject(UserAdmin);

  protected readonly filters = new FormGroup({
    userId: new FormControl('', { nonNullable: true }),
    action: new FormControl('', { nonNullable: true }),
    from: new FormControl('', { nonNullable: true }),
    to: new FormControl('', { nonNullable: true }),
  });

  private readonly query = signal<AuditLogQuery>({ pageNumber: 1, pageSize: PAGE_SIZE });

  protected readonly logs = rxResource({
    params: () => this.query(),
    stream: ({ params }) => this.api.search(params),
  });
  protected readonly actions = rxResource({ stream: () => this.api.actions() });

  // only admins and case officers can appear in the log
  protected readonly staff = rxResource({
    stream: () =>
      this.users
        .search({ page: 1, pageSize: MAX_USERS })
        .pipe(map((result) => result.items.filter((user) => user.role !== 'Sponsor'))),
  });

  protected readonly actionOptions = computed(() =>
    this.actions.hasValue() ? this.actions.value() : [],
  );
  protected readonly staffOptions = computed(() =>
    this.staff.hasValue() ? this.staff.value() : [],
  );
  protected readonly range = computed(() => {
    const result = this.logs.hasValue() ? this.logs.value() : null;
    if (!result || result.items.length === 0) return '';
    const from = (result.pageNumber - 1) * result.pageSize + 1;
    return `${from}–${from + result.items.length - 1} of ${result.totalCount}`;
  });

  protected readonly errorMessage = apiErrorMessage;
  protected readonly initialsOf = initialsOf;
  protected readonly actionLabel = auditActionLabel;
  protected readonly toneOf = auditToneOf;

  constructor() {
    this.filters.valueChanges
      .pipe(debounceTime(300), takeUntilDestroyed())
      .subscribe(() => this.applyFilters());
  }

  protected goTo(page: number): void {
    this.query.update((query) => ({ ...query, pageNumber: page }));
  }

  protected clearFilters(): void {
    this.filters.reset();
  }

  private applyFilters(): void {
    const { userId, action, from, to } = this.filters.getRawValue();
    this.query.set({
      pageNumber: 1,
      pageSize: PAGE_SIZE,
      userId: userId ? Number(userId) : undefined,
      action: action || undefined,
      from: from || undefined,
      to: to || undefined,
    });
  }
}