import { Routes } from '@angular/router';

const dashboardLayout = () =>
  import('./Layout/dashboard-layout/dashboard-layout').then((m) => m.DashboardLayout);

export const routes: Routes = [
  {
    path: 'admin',
    loadComponent: dashboardLayout,
    loadChildren: () => import('./Pages/Admin/admin.routes').then((m) => m.adminRoutes),
  },
  {
    path: 'staff',
    loadComponent: dashboardLayout,
    loadChildren: () => import('./Pages/Staff/staff.routes').then((m) => m.staffRoutes),
  },
  {
    path: 'sponsor',
    loadComponent: dashboardLayout,
    loadChildren: () => import('./Pages/Sponsor/sponsor.routes').then((m) => m.sponsorRoutes),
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
        loadComponent: () => import('./Pages/login/login').then((m) => m.Login),
      },
      {
        path: '**',
        title: 'Page not found | KafalaHub',
        loadComponent: () => import('./Pages/not-found/not-found').then((m) => m.NotFound),
      },
    ],
  },
];