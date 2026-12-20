import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UserRole } from '../../Models/auth';
import { Auth } from '../Services/auth';
import { homeRouteFor } from '../Utils/home-route';

/** Lets only the given roles in. Visitors go to login, other roles go to their own area. */
export function roleGuard(...roles: UserRole[]): CanActivateFn {
  return (_route, state) => {
    const session = inject(Auth).snapshot();
    const router = inject(Router);

    if (!session) {
      return router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
    }
    return roles.includes(session.role) ? true : router.parseUrl(homeRouteFor(session.role));
  };
}