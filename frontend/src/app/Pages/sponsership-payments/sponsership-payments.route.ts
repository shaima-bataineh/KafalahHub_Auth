import { Route } from '@angular/router';

export const sponsershipPaymentsRoute: Route = {
  path: 'sponsorships/:id/payments',
  title: 'Sponsorship payments | KafalaHub',
  loadComponent: () =>
    import('./sponsership-payments').then((m) => m.SponsershipPayments),
};
