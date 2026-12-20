import { UserRole } from '../../Models/auth';

const AREAS: Record<UserRole, string> = {
  Admin: '/admin',
  CaseOfficer: '/staff',
  Sponsor: '/sponsor',
};

/** The URL prefix of the area that belongs to a role. */
export function areaOf(role: UserRole): string {
  return AREAS[role];
}