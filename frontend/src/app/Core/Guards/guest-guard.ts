import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Auth } from '../Services/auth';
import { homeRouteFor } from '../Utils/home-route';

/** Pages for visitors only (login, register). A logged-in user goes to his own area. */
export const guestGuard: CanActivateFn = () => {
  const session = inject(Auth).snapshot();
  return session ? inject(Router).parseUrl(homeRouteFor(session.role)) : true;
};