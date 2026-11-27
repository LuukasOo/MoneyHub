import { Routes } from '@angular/router';
import { provideGraficos } from '../../core/config/graficos';

export default [
  {
    path: '',
    providers: [provideGraficos()],
    loadComponent: () => import('./dashboard.page').then((m) => m.DashboardPage),
  },
] satisfies Routes;
