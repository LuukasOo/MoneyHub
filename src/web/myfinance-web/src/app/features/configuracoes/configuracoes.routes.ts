import { Routes } from '@angular/router';

export default [
  {
    path: '',
    loadComponent: () => import('./configuracoes.page').then((m) => m.ConfiguracoesPage),
  },
] satisfies Routes;
