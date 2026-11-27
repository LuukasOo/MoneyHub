import { Routes } from '@angular/router';

export default [
  {
    path: '',
    loadComponent: () => import('./categorias.page').then((m) => m.CategoriasPage),
  },
] satisfies Routes;
