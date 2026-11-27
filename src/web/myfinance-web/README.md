# Cofre · Finanças pessoais

Front-end de controle de finanças pessoais em Angular 22 (standalone components, signals, zoneless/OnPush), Tailwind CSS 4, ng2-charts (Chart.js) e Lucide.

## Requisitos

- Node.js **22.22.3+** ou **24.15+** (exigido pelo Angular 22)

## Comandos

```bash
npm install
npm start          # http://localhost:4200
npm run build      # build de produção em dist/
```

## Estrutura

```
src/app/
  core/
    config/        ícones registrados, tema dos gráficos, URL da API
    interceptors/  apiInterceptor (prefixo /api) e erroHttpInterceptor
    models/        Transacao, Categoria, Meta, Conta, Cartao, Usuario
    services/      services com Observables + mock/ (dados e repositório em memória)
    utils/         datas, cálculos financeiros, formatação de moeda
  shared/
    components/    card, button, modal, input, select, toggle, badge, progress-bar,
                   empty-state, gráficos, toast, diálogo de confirmação...
    pipes/         moedaBrl, dataBr, percentual
    directives/    appAutofoco, appCliqueFora
    forms/         CampoBase (ControlValueAccessor), mensagens de erro, validadores
  layout/          shell, sidebar, header, bottom-nav, drawer
  features/        dashboard, transacoes, categorias, metas, contas, relatorios, configuracoes
```

## Design system

As cores são variáveis CSS em `src/styles.css` (`--fin-*`) e estendidas em `tailwind.config.js`
(carregado via `@config`). Classes: `bg-fundo`, `bg-superficie`, `bg-superficie-alta`, `border-borda`,
`text-conteudo`, `text-conteudo-suave`, `bg-destaque`, `hover:bg-destaque-escuro`, `bg-destaque-suave`,
`text-receita`, `text-despesa`.

## Integração com back-end

Os services (`core/services/*.service.ts`) retornam `Observable` e usam um `RepositorioMock` em memória
com latência simulada. Para integrar, troque o repositório por chamadas `HttpClient` para `/api/...`
mantendo as assinaturas. O `HttpClient` já está configurado com os interceptors, e a URL base fica em
`core/config/api.config.ts`. Os ajustes de saldo e fatura feitos em `TransacaoService` existem só por
causa do mock e devem passar a ser calculados pelo servidor.
