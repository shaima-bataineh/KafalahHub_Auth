import { DatePipe } from '@angular/common';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { timer } from 'rxjs';
import { JobService } from '../../../Core/Services/job';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { JOB_DETAILS, JobDetails, RecurringJob } from '../../../Models/job';

interface JobResult {
  ok: boolean;
  text: string;
}

/** Admin page: the recurring jobs, each with a Run now button (for the demo). */
@Component({
  selector: 'app-jobs',
  imports: [DatePipe],
  templateUrl: './jobs.html',
  styleUrl: './jobs.css',
})
export class Jobs {
  private readonly jobService = inject(JobService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly jobs = signal<RecurringJob[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal('');
  /** The job that is being triggered now. */
  protected readonly running = signal<string | null>(null);
  /** The last result of each job, by job id. */
  protected readonly results = signal<Record<string, JobResult>>({});

  constructor() {
    this.load();
  }

  protected load(): void {
    this.loading.set(true);
    this.error.set('');

    this.jobService.getAll().subscribe({
      next: (jobs) => {
        this.jobs.set(jobs);
        this.loading.set(false);
      },
      error: (error: unknown) => {
        this.error.set(apiErrorMessage(error));
        this.loading.set(false);
      },
    });
  }

  protected detailsOf(job: RecurringJob): JobDetails {
    return (
      JOB_DETAILS[job.id] ?? {
        title: job.id,
        description: '',
        schedule: job.cron,
        icon: 'gear',
      }
    );
  }

  protected runNow(job: RecurringJob): void {
    this.running.set(job.id);
    this.setResult(job.id, null);

    this.jobService.trigger(job.id).subscribe({
      next: (response) => {
        this.running.set(null);
        this.setResult(job.id, { ok: true, text: response.message });
        // The job runs in the background: look again for the new "last run" shortly.
        timer(4000)
          .pipe(takeUntilDestroyed(this.destroyRef))
          .subscribe(() => this.refresh());
      },
      error: (error: unknown) => {
        this.running.set(null);
        this.setResult(job.id, { ok: false, text: apiErrorMessage(error) });
      },
    });
  }

  /** Reloads the list without showing the loading spinner. */
  private refresh(): void {
    this.jobService.getAll().subscribe({
      next: (jobs) => this.jobs.set(jobs),
      error: () => undefined,
    });
  }

  private setResult(id: string, result: JobResult | null): void {
    this.results.update((all) => {
      const { [id]: _removed, ...rest } = all;
      return result ? { ...rest, [id]: result } : rest;
    });
  }
}