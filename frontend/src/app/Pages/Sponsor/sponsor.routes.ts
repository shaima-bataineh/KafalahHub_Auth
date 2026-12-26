import { Routes } from '@angular/router';
import { profileRoute } from '../Account/profile.route';
import { sponsershipPaymentsRoute } from '../sponsership-payments/sponsership-payments.route';
import { sponsorshipDisbursementRoute } from '../sponsorship-disbursement/sponsorship-disbursement.route';
export const sponsorRoutes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
  {
    path: 'dashboard',
    title: 'Dashboard | KafalaHub',
    loadComponent: () =>
      import('./sponsor-dashboard/sponsor-dashboard').then((m) => m.SponsorDashboard),
  },
  {
    path: 'sponsorships',
    title: 'My sponsorships | KafalaHub',
    loadComponent: () =>
      import('./my-sponsorships/my-sponsorships').then((m) => m.MySponsorships),
  },
  {
    path: 'payment/success',
    title: 'Payment Success | KafalaHub',
    loadComponent: () =>
      import('./payment-success/payment-success').then((m) => m.PaymentSuccess),
  },
  {
    path: 'payment/cancel',
    title: 'Payment Cancelled | KafalaHub',
    loadComponent: () =>
      import('./payment-cancel/payment-cancel').then((m) => m.PaymentCancel),
  },
  sponsershipPaymentsRoute,
  sponsorshipDisbursementRoute,
  {
    path: 'children',
    title: 'Browse children | KafalaHub',
    loadComponent: () =>
      import('./browse-children/browse-children').then((m) => m.BrowseChildren),
  },
  {
    path: 'donations',
    title: 'My donations | KafalaHub',
    loadComponent: () => import('./my-donations/my-donations').then((m) => m.MyDonations),
  },
  {
    path: 'donate',
    title: 'Donate | KafalaHub',
    loadComponent: () => import('../donate/donate').then((m) => m.Donate),
  },
  profileRoute,
];