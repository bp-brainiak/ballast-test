import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./ballast-list/ballast-list').then((m) => m.BallastList),
  },
];
