export type AuditTone = 'good' | 'bad' | 'info';

/** "AccountDeactivated" becomes "Account deactivated". */
export function auditActionLabel(action: string): string {
  const words = action.replace(/([a-z])([A-Z])/g, '$1 $2').toLowerCase();
  return words.charAt(0).toUpperCase() + words.slice(1);
}

/** The colour group of an action pill. */
export function auditToneOf(action: string): AuditTone {
  if (action.includes('Rejected') || action.includes('Deactivated')) return 'bad';
  if (action.includes('Approved') || action.includes('Activated') || action.includes('Paid')) {
    return 'good';
  }
  return 'info';
}