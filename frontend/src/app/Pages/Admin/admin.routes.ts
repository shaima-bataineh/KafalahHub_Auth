import { Routes } from '@angular/router';

// Only sample data in this layout. Add the role guard before connecting staff APIs.
export const adminRoutes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  {
    path: 'dashboard',
    title: 'Dashboard | KafalaHub',
    loadComponent: () => import('./dashboard/dashboard').then((m) => m.Dashboard),
  },
  {
    path: 'beneficiaries',
    title: 'Beneficiaries | KafalaHub',
    loadComponent: () => import('./beneficiaries/beneficiaries').then((m) => m.Beneficiaries),
  },
];
