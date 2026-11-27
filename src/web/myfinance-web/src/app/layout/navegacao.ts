export interface ItemNavegacao {
  rota: string;
  rotulo: string;
  icone: string;
}

export const NAVEGACAO_PRINCIPAL: readonly ItemNavegacao[] = [
  { rota: '/dashboard', rotulo: 'Dashboard', icone: 'layout-dashboard' },
  { rota: '/transacoes', rotulo: 'Transações', icone: 'arrow-left-right' },
  { rota: '/categorias', rotulo: 'Categorias', icone: 'tags' },
  { rota: '/metas', rotulo: 'Metas', icone: 'target' },
  { rota: '/contas', rotulo: 'Contas e cartões', icone: 'wallet' },
  { rota: '/relatorios', rotulo: 'Relatórios', icone: 'chart-column' },
];

export const NAVEGACAO_SECUNDARIA: readonly ItemNavegacao[] = [
  { rota: '/configuracoes', rotulo: 'Configurações', icone: 'settings' },
];
