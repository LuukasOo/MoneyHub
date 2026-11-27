import { Routes } from '@angular/router';
import { ShellComponent } from './layout/shell/shell.component';

export interface DadosRota {
  titulo: string;
  subtitulo?: string;
}

export const routes: Routes = [
  {
    path: '',
    component: ShellComponent,
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        title: 'Dashboard · Finanças',
        data: { titulo: 'Dashboard', subtitulo: 'Visão geral das suas finanças' } satisfies DadosRota,
        loadChildren: () => import('./features/dashboard/dashboard.routes'),
      },
      {
        path: 'transacoes',
        title: 'Transações · Finanças',
        data: { titulo: 'Transações', subtitulo: 'Receitas e despesas registradas' } satisfies DadosRota,
        loadChildren: () => import('./features/transacoes/transacoes.routes'),
      },
      {
        path: 'categorias',
        title: 'Categorias · Finanças',
        data: { titulo: 'Categorias e orçamentos', subtitulo: 'Limites de gasto por categoria' } satisfies DadosRota,
        loadChildren: () => import('./features/categorias/categorias.routes'),
      },
      {
        path: 'metas',
        title: 'Metas · Finanças',
        data: { titulo: 'Metas', subtitulo: 'Acompanhe seus objetivos financeiros' } satisfies DadosRota,
        loadChildren: () => import('./features/metas/metas.routes'),
      },
      {
        path: 'contas',
        title: 'Contas e cartões · Finanças',
        data: { titulo: 'Contas e cartões', subtitulo: 'Saldos, faturas e limites' } satisfies DadosRota,
        loadChildren: () => import('./features/contas/contas.routes'),
      },
      {
        path: 'relatorios',
        title: 'Relatórios · Finanças',
        data: { titulo: 'Relatórios', subtitulo: 'Análise por período e categoria' } satisfies DadosRota,
        loadChildren: () => import('./features/relatorios/relatorios.routes'),
      },
      {
        path: 'configuracoes',
        title: 'Configurações · Finanças',
        data: { titulo: 'Configurações', subtitulo: 'Perfil e preferências' } satisfies DadosRota,
        loadChildren: () => import('./features/configuracoes/configuracoes.routes'),
      },
      { path: '**', redirectTo: 'dashboard' },
    ],
  },
];
