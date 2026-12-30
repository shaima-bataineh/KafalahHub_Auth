import { Routes } from '@angular/router';
import { sponsorshipDisbursementRoute } from '../sponsorship-disbursement/sponsorship-disbursement.route';
import { staffRoutes } from '../Staff/staff.routes';

// The admin sees every staff page, plus the pages only the admin manages.
export const adminRoutes: Routes = [
  
  {
    path: 'beneficiaries',
    title: 'Beneficiaries | KafalaHub',
    loadComponent: () =>
      import('./beneficiaries/beneficiaries').then((m) => m.Beneficiaries),
  },

...staffRoutes,
  sponsorshipDisbursementRoute,
  {
    path: 'users',
    title: 'User management | KafalaHub',
    loadComponent: () => import('./users/users').then((m) => m.Users),
  },
  {
    path: 'need-categories',
    title: 'Need categories | KafalaHub',
    loadComponent: () =>
      import('./need-categories/need-categories').then((m) => m.NeedCategories),
  },
  {
    path: 'jobs',
    title: 'Background jobs | KafalaHub',
    loadComponent: () => import('./jobs/jobs').then((m) => m.Jobs),
  },
  {
    path: 'audit-log',
    title: 'Audit log | KafalaHub',
    loadComponent: () => import('./audit-log/audit-log').then((m) => m.AuditLog),
  },
];