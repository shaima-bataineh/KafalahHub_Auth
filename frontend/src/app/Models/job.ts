/** A recurring job as the API returns it (GET /api/Jobs). */
export interface RecurringJob {
  id: string;
  cron: string;
  lastExecution: string | null;
  nextExecution: string | null;
}

/** Text shown for a job. The API only sends the id, schedule and run times. */
export interface JobDetails {
  title: string;
  description: string;
  schedule: string;
  icon: string;
}

export const JOB_DETAILS: Record<string, JobDetails> = {
  'payment-reminder': {
    title: 'Payment reminders',
    description: 'Emails the sponsors whose monthly payment is due.',
    schedule: 'Every day at 08:00',
    icon: 'envelope',
  },
  'payment-due-notifications': {
    title: 'Payment due notifications',
    description: 'Creates in-app notifications for sponsors whose payment is due.',
    schedule: 'Every day at 08:05',
    icon: 'bell',
  },
  'pause-overdue-sponsorships': {
    title: 'Pause overdue sponsorships',
    description: 'Pauses the sponsorships whose payment is overdue.',
    schedule: 'Every day at 00:00',
    icon: 'pause-circle',
  },
  'cleanup-pending-donations': {
    title: 'Clean up pending donations',
    description: 'Marks donations that stayed pending for 24 hours as failed.',
    schedule: 'Every day at 00:05',
    icon: 'trash',
  },
};