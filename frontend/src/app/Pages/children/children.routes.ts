import { Routes } from '@angular/router';

export const childrenRoutes: Routes = [
  {
    path: '',
    title: 'Sponsor a child | KafalaHub',
    loadComponent: () => import('./children').then((m) => m.Children),
  },
  {
    path: ':id',
    title: 'Child profile | KafalaHub',
    loadComponent: () => import('../child-details/child-details').then((m) => m.ChildDetails),
  },
];
