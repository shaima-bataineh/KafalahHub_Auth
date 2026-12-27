import { Routes } from '@angular/router';
import { profileRoute } from '../Account/profile.route';
import { sponsershipPaymentsRoute } from '../sponsership-payments/sponsership-payments.route';
// Pages shared by the admin and the case officer.
export const staffRoutes: Routes = [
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
  {
  path: 'beneficiaries/create',
  title: 'Add Beneficiary | KafalaHub',
  loadComponent: () =>
    import('../Admin/beneficiaries/beneficiary-form/beneficiary-form')
      .then((m) => m.BeneficiaryForm),
},
{
  path: 'beneficiaries/:id/edit',
  title: 'Edit Beneficiary | KafalaHub',
  loadComponent: () =>
    import('../Admin/beneficiaries/beneficiary-form/beneficiary-form')
      .then((m) => m.BeneficiaryForm),
},
  {
  path: 'beneficiaries/:id',
  title: 'Beneficiary Details | KafalaHub',
  loadComponent: () =>
    import('../child-details/child-details').then((m) => m.ChildDetails),
},
  {
    path: 'sponsorships',
    title: 'Sponsorships | KafalaHub',
    loadComponent: () => import('./sponsorships/sponsorships').then((m) => m.Sponsorships),
  },
  sponsershipPaymentsRoute,
  {
    path: 'sponsorship-requests',
    title: 'Sponsorship requests | KafalaHub',
    loadComponent: () =>
      import('./sponsorship-requests/sponsorship-requests').then((m) => m.SponsorshipRequests),
  },
  {
    path: 'disbursements',
    title: 'Disbursements | KafalaHub',
    loadComponent: () => import('./disbursements/disbursements').then((m) => m.Disbursements),

  },
  {
    path: 'disbursements/:id',
    title: 'Disbursements:id | KafalaHub',
    loadComponent: () => import('./disbursement-details/disbursement-details').then((m) => m.DisbursementDetails),

  },
  {
    path: 'donations-reports',
    title: 'Donations & reports | KafalaHub',
    loadComponent: () =>
      import('./donations-reports/donations-reports').then((m) => m.DonationsReports),
  },
  {
    path: 'donations-staff',
    title: 'Donations |  KafalaHub',
    loadComponent: () =>
      import('./Donations/donations-staff/donations-staff').then((m) => m.DonationsStaff),
  },
  profileRoute,
];
