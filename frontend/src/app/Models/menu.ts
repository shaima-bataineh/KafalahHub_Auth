import { UserRole } from './auth';

export interface MenuItem {
  label: string;
  path: string;
  icon: string;
}

export interface MenuGroup {
  heading: string;
  items: MenuItem[];
  /** Roles that see this group. Leave empty to show it to everyone. */
  roles?: UserRole[];
}