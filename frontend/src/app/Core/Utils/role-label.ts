import { UserRole } from '../../Models/auth';

const ROLE_LABELS: Record<UserRole, string> = {
  Admin: 'Admin',
  CaseOfficer: 'Case officer',
  Sponsor: 'Sponsor',
};

/** The role name as it should be shown to people. */
export function roleLabelOf(role: UserRole): string {
  return ROLE_LABELS[role];
}