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
  {
  path: 'beneficiaries/create',
  title: 'Add Beneficiary | KafalaHub',
  loadComponent: () =>
    import('./beneficiaries/beneficiary-form/beneficiary-form')
      .then((m) => m.BeneficiaryForm),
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
];