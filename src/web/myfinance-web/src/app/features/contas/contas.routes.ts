import { Routes } from '@angular/router';

export default [
  {
    path: '',
    loadComponent: () => import('./contas.page').then((m) => m.ContasPage),
  },
] satisfies Routes;
