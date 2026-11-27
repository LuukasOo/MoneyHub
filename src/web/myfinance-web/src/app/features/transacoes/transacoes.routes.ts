import { Routes } from '@angular/router';

export default [
  {
    path: '',
    loadComponent: () => import('./transacoes.page').then((m) => m.TransacoesPage),
  },
] satisfies Routes;
