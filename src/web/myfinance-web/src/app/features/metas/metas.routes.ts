import { Routes } from '@angular/router';

export default [
  {
    path: '',
    loadComponent: () => import('./metas.page').then((m) => m.MetasPage),
  },
] satisfies Routes;
