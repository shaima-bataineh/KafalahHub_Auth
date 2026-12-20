import { UserRole } from '../../Models/auth';
import { areaOf } from '../Navigation/areas';

/** Where a user lands after login and when they click their name in the website header. */
export function homeRouteFor(role: UserRole): string {
  return `${areaOf(role)}/dashboard`;
}