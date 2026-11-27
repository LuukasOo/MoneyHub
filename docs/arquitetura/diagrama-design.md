# MoneyHub.IA — Diagrama de design

Automação de achadinhos da Shopee: busca ofertas na API de Afiliados, grava as aprovadas no banco
(Supabase/PostgreSQL) e envia ao grupo do WhatsApp pela uazapi. O Worker só orquestra; as regras ficam na API.

**Hospedagem (alvo):** VPS KVM Linux da Hostinger, com API e Worker em containers Docker.
**Banco:** Supabase (PostgreSQL gerenciado), acessado via `Npgsql`.

Imagens prontas (PNG) em [`imagens/`](imagens/): [implantação](imagens/01-implantacao.png) ·
[componentes](imagens/02-componentes.png) · [dependências](imagens/03-dependencias-projetos.png) ·
[busca](imagens/04-fluxo-busca.png) · [envio](imagens/05-fluxo-envio.png) ·
[expurgo](imagens/06-fluxo-expurgo.png) · [modelo de dados](imagens/07-modelo-dados.png).
Para regerar: `npx -y @mermaid-js/mermaid-cli -i diagrama-design.md -o out.md -e png -s 2 -b white`.

## 1. Implantação (deployment)

```mermaid
flowchart LR
    ADM(["Administrador<br/>(Swagger / testes)"])

    subgraph VPS["Hostinger VPS KVM — Linux"]
        direction TB
        subgraph Docker["Docker Engine · docker compose · rede interna moneyhub-net"]
            direction LR
            WK["<b>moneyhub-worker</b><br/>.NET 10 Worker Service<br/>restart: unless-stopped"]
            API["<b>moneyhub-api</b><br/>ASP.NET Core 10<br/>porta 8080<br/>restart: unless-stopped"]
            WK == "HTTP http://moneyhub-api:8080" ==> API
        end
        ENV[/"Variáveis de ambiente / .env<br/>Shopee, uazapi, OpenAI, ConnectionString"/]
        ENV -.-> API
    end

    subgraph Supabase["Supabase (nuvem)"]
        PG[("PostgreSQL<br/>OfertasSalvas<br/>PaginacaoShopee")]
    end

    SHOPEE["Shopee Affiliate API<br/>GraphQL productOfferV2"]
    UAZ["uazapi<br/>/send/text · /send/media"]
    WPP(["Grupo WhatsApp"])
    OPENAI["OpenAI<br/>(registrado, ainda sem uso)"]

    API == "TLS · Npgsql · pooler" ==> PG
    API == "HTTPS" ==> SHOPEE
    API == "HTTPS" ==> UAZ
    UAZ --> WPP
    API -.-> OPENAI
    ADM -. "opcional (firewall / proxy)" .-> API
```

- Só a API acessa o banco e os serviços externos. O Worker conversa apenas com a API, pela rede interna do Docker.
- Segredos (AppId/PassWord da Shopee, Token da uazapi, ApiKey da OpenAI, senha do Supabase) entram por variáveis de ambiente, nunca na imagem.
- Os containers rodam em UTC; as regras usam o fuso `America/Sao_Paulo`, então a imagem precisa ter `tzdata` (as imagens Debian oficiais do .NET já têm; Alpine/chiseled não).

## 2. Visão de componentes

```mermaid
flowchart LR
    subgraph Schedulers["Container moneyhub-worker (src/schedulers)"]
        direction TB
        W["<b>MoneyHub.IA.Worker</b><br/>AutomacaoOfertasWorker<br/>(BackgroundService, ciclo de 1 min)"]
        CED["ControleEnvioDiario<br/>09h–23h · intervalo · limite 84/dia"]
        MAC["MoneyHubApiClient<br/>(IHttpClientFactory)"]
        W --> CED
        W --> MAC
    end

    subgraph Api["Container moneyhub-api (src/api/MoneyHub.IA)"]
        direction TB

        subgraph ApiLayer["MoneyHub.IA.Api"]
            OC["OfertasController<br/>GET /ofertas/shopee/buscar<br/>GET /ofertas/shopee/selecionadas<br/>POST /ofertas/enviar<br/>GET /ofertas/enviadas/limpar"]
        end

        subgraph App["MoneyHub.IA.Application"]
            BUC["BuscarOfertasUseCase<br/>filtros + meta diária"]
            EUC["EnviarOfertaSalvaUseCase<br/>monta mensagem + gatilho"]
            LUC["LimparOfertasEnviadasUseCase<br/>expurgo (retenção 7 dias)"]
        end

        subgraph Domain["MoneyHub.IA.Domain"]
            DI["Interfaces<br/>IShopeeClient · IUazapiClient<br/>IOfertaSalvaRepository<br/>IPaginacaoShopeeRepository<br/>IRepositoryOpenAI"]
            DM["Modelos<br/>ProdutoShopee · OfertaSalva<br/>ResumoBuscaOfertas · Result<br/>FormatadorDeMensagem"]
        end

        subgraph Infra["MoneyHub.IA.Infra"]
            SC["ShopeeClient"]
            UC["UazapiClient"]
            GPT["GptService"]
            OSR["OfertaSalvaRepository"]
            PSR["PaginacaoShopeeRepository"]
            INI["Inicializador do banco<br/>(cria tabelas na subida)"]
        end

        IOC["MoneyHub.IA.IoC<br/>DependencyInjection"]

        OC --> BUC & EUC & LUC
        BUC --> DI
        EUC --> DI
        LUC --> DI
        Infra -. "implementa interfaces" .-> Domain
        IOC -. registra .-> Infra
        IOC -. registra .-> App
    end

    DB[("Supabase PostgreSQL<br/>OfertasSalvas<br/>PaginacaoShopee")]
    SHOPEE["Shopee Affiliate API<br/>GraphQL productOfferV2<br/>(assinatura SHA256)"]
    UAZ["uazapi<br/>/send/text · /send/media"]
    WPP(["Grupo WhatsApp"])
    OPENAI["OpenAI<br/>(registrado, ainda sem uso)"]

    MAC == "HTTP (rede Docker)" ==> OC
    SC == "HTTPS POST GraphQL" ==> SHOPEE
    UC == "HTTPS POST" ==> UAZ
    UAZ --> WPP
    GPT -.-> OPENAI
    OSR --> DB
    PSR --> DB
    INI --> DB
```

## 3. Dependências entre projetos

```mermaid
flowchart BT
    Domain["MoneyHub.IA.Domain"]
    Application["MoneyHub.IA.Application"] --> Domain
    Infra["MoneyHub.IA.Infra"] --> Domain
    IoC["MoneyHub.IA.IoC"] --> Application & Infra
    Api["MoneyHub.IA.Api"] --> Application & IoC
    Worker["MoneyHub.IA.Worker"] -. "HTTP (sem referência de projeto)" .-> Api
```

## 4. Fluxos do Worker

Executados em sequência a cada ciclo, nunca em paralelo.

| Processo | Quando | Endpoint |
|---|---|---|
| Expurgo | na subida e a cada 24 h | `GET /ofertas/enviadas/limpar` |
| Busca | na subida e a cada 1 h | `GET /ofertas/shopee/selecionadas` |
| Envio | 09h–23h, intervalo de `60 / MensagensPorHora` min, até 84/dia | `POST /ofertas/enviar` |

### 4.1 Busca de ofertas (meta diária + paginação)

```mermaid
sequenceDiagram
    autonumber
    participant W as Worker
    participant API as OfertasController
    participant UC as BuscarOfertasUseCase
    participant SC as ShopeeClient
    participant DB as Supabase
    participant S as Shopee API

    W->>API: GET /ofertas/shopee/selecionadas
    API->>UC: ExecutarAsync(50)
    UC->>DB: conta ofertas gravadas hoje (fuso São Paulo)
    alt gravadas hoje >= meta (84)
        UC-->>API: "Meta do dia já atendida"
    else abaixo da meta
        loop até meta, fim do catálogo ou 5 páginas
            UC->>SC: BuscarProdutosAsync(50)
            SC->>DB: lê última página (PaginacaoShopee)
            SC->>S: productOfferV2(page = última + 1, limit 50)
            S-->>SC: nodes + pageInfo.hasNextPage
            SC->>DB: grava página atual (ou 0 se acabou)
            SC-->>UC: produtos
            UC->>UC: aplica filtros (preço, comissão, vendas, nota)
            UC->>DB: insere OfertasSalvas (Aguardando), ignorando ItemId repetido
            UC->>DB: reconta gravadas hoje
        end
        UC-->>API: ResumoBuscaOfertas
    end
    API-->>W: 200 { mensagem, resumo }
```

### 4.2 Envio de oferta ao grupo

```mermaid
sequenceDiagram
    autonumber
    participant W as Worker
    participant C as ControleEnvioDiario
    participant API as OfertasController
    participant UC as EnviarOfertaSalvaUseCase
    participant DB as Supabase
    participant U as uazapi
    participant G as Grupo WhatsApp

    W->>C: ReservarEnvio()
    alt fora do horário, intervalo não cumprido ou limite atingido
        C-->>W: false (não envia)
    else liberado
        C-->>W: true
        W->>API: POST /ofertas/enviar
        API->>UC: ExecutarAsync
        UC->>DB: próxima oferta Aguardando
        alt nenhuma oferta
            UC-->>API: "Nenhuma oferta disponível"
        else oferta encontrada
            UC->>UC: monta mensagem (gatilho aleatório + preço + link)
            UC->>U: /send/media (com imagem) ou /send/text
            U->>G: mensagem
            UC->>DB: Status = Enviado, EnviadoEm = agora
        end
        API-->>W: 200 { mensagem }
    end
```

### 4.3 Expurgo de ofertas enviadas

```mermaid
sequenceDiagram
    autonumber
    participant W as Worker
    participant API as OfertasController
    participant UC as LimparOfertasEnviadasUseCase
    participant DB as Supabase

    W->>API: GET /ofertas/enviadas/limpar
    API->>UC: ApagarOfertasEnviadasAntigasAsync
    UC->>UC: corte = início do dia (hoje − 7) em São Paulo
    UC->>DB: DELETE WHERE Status = Enviado AND EnviadoEm < corte
    DB-->>UC: qtd apagada
    API-->>W: 200 { mensagem, apagadas }
```

## 5. Modelo de dados (Supabase / PostgreSQL)

```mermaid
erDiagram
    OfertasSalvas {
        text ItemId PK
        text Nome "NULL"
        numeric Preco "NULL"
        integer DescontoPercentual "NULL"
        text UrlImagem "NULL"
        text LinkAfiliado "NULL"
        smallint Status "1 = Aguardando, 2 = Enviado"
        timestamptz CriadaEm
        timestamptz EnviadoEm "NULL"
    }
    PaginacaoShopee {
        integer Id PK "sempre 1"
        integer UltimaPagina "0 = recomeça o ciclo"
    }
```

Índice: `(Status, CriadaEm)` em `OfertasSalvas`.

## 6. Configurações principais

| Onde | Chave | Valor / origem |
|---|---|---|
| API `ConnectionStrings` | `MoneyHub` | string do Supabase (`Host=...pooler.supabase.com;Port=6543;SSL Mode=Require;...`) via variável de ambiente |
| API `ShopeeIntegration` | `Url`, `AppId`, `PassWord` | AppId/PassWord via variável de ambiente |
| API `ShopeeIntegration` | `MetaOfertasDia` / `MaxPaginasPorExecucao` | 84 / 5 |
| API `Ofertas` | `DiasRetencaoOfertasEnviadas` | 7 |
| API `Ofertas:Envio` | `GrupoId` | JID do grupo |
| API `Uazapi` | `BaseUrl`, `Token` | Token via variável de ambiente |
| Worker `Automacao` | `ApiBaseUrl` | `http://moneyhub-api:8080/` no Docker (`https://localhost:7361/` local) |
| Worker `Automacao` | `Busca:Intervalo` / `Expurgo:Intervalo` | 1 h / 24 h |
| Worker `Automacao:Envio` | `HoraInicio`, `HoraFim`, `MensagensPorHora`, `LimiteDiario` | 9, 23, 6, 84 |

No Docker, chaves aninhadas usam `__`, ex.: `Automacao__ApiBaseUrl`, `ShopeeIntegration__AppId`, `ConnectionStrings__MoneyHub`.

## 7. Situação atual x alvo

| Item | Hoje no código | Alvo |
|---|---|---|
| Banco | Supabase PostgreSQL (`Npgsql`) — migrado | — |
| Datas | `timestamptz` — migrado | — |
| Inserção sem duplicar | `ON CONFLICT (item_id) DO NOTHING` — migrado | — |
| Inicialização | `PostgresInicializador` (`CREATE TABLE IF NOT EXISTS`) — migrado | — |
| Execução | `dotnet run` local | imagens Docker + `docker compose` na VPS |
| Arquivos Docker | não existem | `Dockerfile` da API e do Worker + `docker-compose.yml` |

O impacto da troca de banco fica restrito ao `MoneyHub.IA.Infra` (repositórios, fábrica de conexão e inicializador) e ao registro no `MoneyHub.IA.IoC`; Domain, Application, API e Worker não mudam.
