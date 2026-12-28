import { Routes } from '@angular/router';
import { guestGuard } from './Core/Guards/guest-guard';
import { roleGuard } from './Core/Guards/role-guard';

const dashboardLayout = () =>
  import('./Layout/dashboard-layout/dashboard-layout').then((m) => m.DashboardLayout);

export const routes: Routes = [
  {
    path: 'admin',
    canActivate: [roleGuard('Admin')],
    loadComponent: dashboardLayout,
    loadChildren: () => import('./Pages/Admin/admin.routes').then((m) => m.adminRoutes),
  },
  {
    path: 'staff',
    canActivate: [roleGuard('CaseOfficer')],
    loadComponent: dashboardLayout,
    loadChildren: () => import('./Pages/Staff/staff.routes').then((m) => m.staffRoutes),
  },
  {
    path: 'sponsor',
    canActivate: [roleGuard('Sponsor')],
    loadComponent: dashboardLayout,
    loadChildren: () => import('./Pages/Sponsor/sponsor.routes').then((m) => m.sponsorRoutes),
  },
  {
    path: 'register',
    title: 'Create account | KafalaHub',
    canActivate: [guestGuard],
    loadComponent: () => import('./Pages/register/register').then((m) => m.Register),
  },
  {
    path: '',
    loadComponent: () => import('./Layout/public-layout/public-layout').then((m) => m.PublicLayout),
    children: [
      {
        path: '',
        pathMatch: 'full',
        title: 'KafalaHub | Child sponsorship in Jordan',
        loadComponent: () => import('./Pages/home/home').then((m) => m.Home),
      },
      {
        path: 'children',
        loadChildren: () =>
          import('./Pages/children/children.routes').then((m) => m.childrenRoutes),
      },
      {
        path: 'donate',
        title: 'Donate | KafalaHub',
        loadComponent: () => import('./Pages/donate/donate').then((m) => m.Donate),
      },
      {
        path: 'login',
        title: 'Log in | KafalaHub',
        canActivate: [guestGuard],
        loadComponent: () => import('./Pages/login/login').then((m) => m.Login),
      },
      {
        path: 'reset-password',
        title: 'Choose a new password | KafalaHub',
        loadComponent: () =>
          import('./Pages/reset-password/reset-password').then((m) => m.ResetPassword),
      },
      {
        path: '**',
        title: 'Page not found | KafalaHub',
        loadComponent: () => import('./Pages/not-found/not-found').then((m) => m.NotFound),
      },
    ],
  },
];