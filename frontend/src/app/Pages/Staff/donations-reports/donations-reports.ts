import { Component, DestroyRef, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { ReportService } from '../../../Core/Services/report.service';
import { ReportRange } from '../../../Models/report';

function ranges(now: Date) {
  const day = (monthOffset: number, date: number) =>
    new Date(Date.UTC(now.getUTCFullYear(), now.getUTCMonth() + monthOffset, date))
      .toISOString()
      .slice(0, 10);
  const today = now.toISOString().slice(0, 10);
  return [
    { label: 'This month', from: day(0, 1), to: today },
    { label: 'Last month', from: day(-1, 1), to: day(0, 0) },
    { label: 'This year', from: today.slice(0, 4) + '-01-01', to: today },
  ];
}

@Component({
  selector: 'app-donations-reports',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './donations-reports.html',
  styleUrl: './donations-reports.css',
})
export class DonationsReports {
  private readonly reports = inject(ReportService);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly presets = ranges(new Date());
  protected readonly busy = signal(false);
  protected readonly error = signal('');
  protected readonly downloaded = signal('');

  protected readonly form = new FormGroup(
    {
      from: new FormControl(this.presets[0].from, {
        nonNullable: true,
        validators: Validators.required,
      }),
      to: new FormControl(this.presets[0].to, {
        nonNullable: true,
        validators: Validators.required,
      }),
    },
    {
      validators: (group) => {
        const { from, to } = group.value;
        if (!from || !to) return null;
        if ([from, to].some((date) => date.length !== 10 || date.startsWith('0000-')))
          return { invalidYear: true };
        return from > to ? { reversed: true } : null;
      },
    },
  );

  protected readonly selection = toSignal(this.form.valueChanges, {
    initialValue: this.form.value,
  });

  constructor() {
    this.form.valueChanges.pipe(takeUntilDestroyed()).subscribe(() => {
      this.error.set('');
      this.downloaded.set('');
    });
  }

  protected select({ from, to }: ReportRange) {
    this.form.setValue({ from, to });
  }

  protected submit() {
    if (this.busy()) return;
    this.form.markAllAsTouched();
    if (this.form.invalid) return;

    this.busy.set(true);
    this.error.set('');
    this.downloaded.set('');
    this.reports
      .download(this.form.getRawValue())
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.busy.set(false)),
      )
      .subscribe({
        next: (filename) => this.downloaded.set(filename),
        error: (error) =>
          this.error.set(
            error instanceof HttpErrorResponse && error.status === 403
              ? 'Your account does not have access to donation reports.'
              : error instanceof HttpErrorResponse && error.status === 0
                ? apiErrorMessage(error)
                : 'Could not download the PDF. Check the date range and try again.',
          ),
      });
  }
}
