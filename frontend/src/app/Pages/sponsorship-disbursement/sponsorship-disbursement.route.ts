import { Route } from '@angular/router';

export const sponsorshipDisbursementRoute: Route = {
  path: 'sponsorships/:beneficiaryId/disbursements',
  title: 'Child disbursements | KafalaHub',
  loadComponent: () =>
    import('./sponsorship-disbursement').then((m) => m.SponsorshipDisbursement),
};
