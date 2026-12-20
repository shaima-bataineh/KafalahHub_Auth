import { Route } from '@angular/router';

/** The My profile page is the same for the admin, the case officer and the sponsor. */
export const profileRoute: Route = {
  path: 'profile',
  title: 'My profile | KafalaHub',
  loadComponent: () => import('./my-profile/my-profile').then((m) => m.MyProfile),
};