import { Routes } from '@angular/router';
import { provideGraficos } from '../../core/config/graficos';

export default [
  {
    path: '',
    providers: [provideGraficos()],
    loadComponent: () => import('./relatorios.page').then((m) => m.RelatoriosPage),
  },
] satisfies Routes;
