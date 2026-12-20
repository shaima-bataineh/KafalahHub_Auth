import { HttpErrorResponse } from '@angular/common/http';

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

const FALLBACK_MESSAGE = 'Something went wrong. Please try again.';

export function apiErrorMessage(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) return FALLBACK_MESSAGE;
  if (error.status === 0) return 'Cannot reach the server. Check that the API is running.';

  const problem = error.error as ProblemDetails | null;
  const firstValidationError = problem?.errors ? Object.values(problem.errors).flat()[0] : undefined;
  return firstValidationError ?? problem?.detail ?? problem?.title ?? FALLBACK_MESSAGE;
}