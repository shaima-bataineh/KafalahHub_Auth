import { Routes } from '@angular/router';
import { staffRoutes } from '../Staff/staff.routes';

// The admin sees every staff page, plus the pages only the admin manages.
export const adminRoutes: Routes = [
  ...staffRoutes,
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
];