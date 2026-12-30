import { UserRole } from '../../Models/auth';
import { MenuGroup } from '../../Models/menu';
import { areaOf } from './areas';

/** Admin and case officer. Groups with `roles` are limited to those roles. */
const STAFF_MENU: MenuGroup[] = [
  {
    heading: 'Account',
    items: [{ label: 'My profile', path: 'profile', icon: 'person-circle' }],
  },
  {
    heading: 'Workspace',
    items: [
      { label: 'Dashboard', path: 'dashboard', icon: 'grid-1x2' },
      { label: 'Beneficiaries', path: 'beneficiaries', icon: 'people' },
      { label: 'Sponsorships', path: 'sponsorships', icon: 'link-45deg' },
      { label: 'Sponsorship requests', path: 'sponsorship-requests', icon: 'inbox' },
      { label: 'Disbursements', path: 'disbursements', icon: 'cash-coin' },
    ],
  },
  {
    heading: 'Donations & Reports',
    items: [
      { label: 'Donations', path: 'donations-staff', icon: 'cash-stack' },
      { label: 'Reports', path: 'donations-reports', icon: 'bar-chart-line' },
    ],
  },
  {
    heading: 'Management',
    roles: ['Admin'],
    items: [
      { label: 'User management', path: 'users', icon: 'person-gear' },
      { label: 'Need categories', path: 'need-categories', icon: 'tags' },
      { label: 'Background jobs', path: 'jobs', icon: 'arrow-repeat' },
      { label: 'Audit log', path: 'audit-log', icon: 'journal-text' },
    ],
  },
];

const SPONSOR_MENU: MenuGroup[] = [
  {
    heading: 'Account',
    items: [{ label: 'My profile', path: 'profile', icon: 'person-circle' }],
  },
  {
    heading: 'Sponsor',
    items: [
      { label: 'Dashboard', path: 'dashboard', icon: 'grid-1x2' },
      { label: 'My sponsorships', path: 'sponsorships', icon: 'link-45deg' },
      { label: 'Browse children', path: 'children', icon: 'heart' },
      { label: 'Donate', path: 'donate', icon: 'gift' },
      { label: 'My donations', path: 'donations', icon: 'cash-coin' },
    ],
  },
];

/** Adds the area prefix (for example "/staff") to every item path. */
function inArea(groups: MenuGroup[], area: string): MenuGroup[] {
  return groups.map((group) => ({
    ...group,
    items: group.items.map((item) => ({ ...item, path: `${area}/${item.path}` })),
  }));
}

/** The sidebar groups the given role is allowed to see (none when logged out). */
export function menuFor(role: UserRole | undefined): MenuGroup[] {
  if (!role) return [];
  const groups =
    role === 'Sponsor'
      ? SPONSOR_MENU
      : STAFF_MENU.filter((group) => !group.roles || group.roles.includes(role));
  return inArea(groups, areaOf(role));
}