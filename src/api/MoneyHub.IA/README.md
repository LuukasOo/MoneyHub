# MoneyHub.IA: disparo de ofertas

`GET /api/ofertas/disparar` escolhe 1 produto da Shopee, gera uma frase de impacto com a OpenAI, salva no SQLite e envia a mensagem ao grupo de WhatsApp pela uazapi. Feito para ser chamado por um scheduler ou pelo n8n.

## Como funciona

1. Busca na Shopee (`productOfferV2`, filtrando na origem por `TermosDeBusca`) e guarda a lista já filtrada em cache.
2. Filtra: preço, vendas, nota e comissão (sem filtro de categoria). Remove nomes duplicados e mantém o de maior nota comercial.
3. Descarta o que já foi enviado em `DiasSemReenvio` (e nomes parecidos). Escolhe a maior nota comercial.
4. Reserva o produto no banco (`Reservado`), gera a frase, envia e confirma (`Enviado`). Se algo falhar, marca `Falhou` e libera o produto.
5. Se não sobrar produto, responde 200 com `NenhumProdutoElegivel` e não envia nada.

A Shopee só é consultada quando o cache expira (`Ofertas:Cache:MinutosDeVida`) ou quando acabam os elegíveis.

## Configuração

Segredos (nunca no `appsettings.json`): User Secrets em desenvolvimento, variáveis de ambiente em produção.

| Chave (variável de ambiente) | Uso |
|---|---|
| `ShopeeIntegration:AppId` (`ShopeeIntegration__AppId`) | App ID da Shopee |
| `ShopeeIntegration:PassWord` (`ShopeeIntegration__PassWord`) | Secret da Shopee (assinatura) |
| `OpenAI:ApiKey` (`OpenAI__ApiKey`) | Chave da OpenAI |
| `Uazapi:Token` (`Uazapi__Token`) | Token da instância uazapi |
| `Seguranca:ApiKey` (`Seguranca__ApiKey`) | Valor exigido no header `X-Api-Key` |

Sem `Seguranca:ApiKey`, o endpoint nega todas as chamadas (500).

```powershell
cd src/api/MoneyHub.IA/MoneyHub.IA.Api
dotnet user-secrets set "Seguranca:ApiKey" "<uma chave longa e aleatória>"
```

Não secretas (`appsettings.json`, seção `Ofertas`):

| Chave | Padrão | O que faz |
|---|---|---|
| `PrecoMinimo` / `PrecoMaximo` | 15 / 200 | Faixa de preço, inclusive |
| `VendasMinimas` | 1000 | Vendas **maiores ou iguais** ao valor |
| `NotaMinima` | 4.6 | Nota **maior ou igual** |
| `ComissaoMinima` | 1.50 | Comissão em reais (`commission`) **maior ou igual** a R$ 1,50 |
| `Categorias[]` | 8 grupos | `Nome`, `CategoriaIds`, `PalavrasChave`. O produto entra se tiver um dos IDs ou uma das palavras no nome. Lista vazia = qualquer categoria |
| `LimiteSimilaridadeNomes` | 0.85 | Acima disso, dois nomes são o "mesmo produto" |
| `DiasSemReenvio` | 1 | 1 = não repetir no mesmo dia |
| `MinutosValidadeReserva` | 10 | Reserva sem confirmação é tratada como abandonada |
| `NotaComercial` | ver arquivo | Pesos e referências da fórmula (documentada em `CalculadoraNotaComercial`) |
| `Variedade` | ativa, 3 h, 5% por envio, máx. 30% | Penaliza categorias com envio recente |
| `Cache` | 45 min / 10 min | Vida do cache e intervalo mínimo entre renovações forçadas |
| `Shopee` | 2 páginas, 3 consultas em paralelo | `TermosDeBusca`, `CategoriaIdsDeBusca`, `MaxPaginas`, `ItensPorPagina` |
| `Frase` | ver arquivo | Prompt em `Prompts/frase-impacto.txt`, últimas 20 frases enviadas ao modelo, 2 novas tentativas, `ReaproveitarFrases` (desligado) |
| `Envio:GrupoId` | `120363410919638948@g.us` | Grupo de destino |
| `JanelaEnvio` | desligada, 09:00 a 23:00, `America/Sao_Paulo` | Se ativa, fora do horário responde 200 `ForaDaJanela`. Início e fim são inclusivos no minuto |

As tabelas `FrasesImpacto` e `ProdutosEnviados` (e os índices) são criadas na subida da API, se não existirem. O arquivo é o definido em `ConnectionStrings:MoneyHub` (`moneyhub.db`, ignorado pelo git).

## Mensagem enviada

A frase de impacto vai no topo, seguida do nome, De/Por, link e aviso (`Ofertas:Mensagem:Aviso`). A linha "De" só aparece quando a Shopee informa desconto (o valor original é estimado a partir do percentual).

```
Sua gaveta bagunçada resolvida por R$ 19,90

🛍️Organizador de Gavetas Colmeia

De ❌ R$ 31,90
🔥 Por✅ R$ 19,90

🛒 Compre aqui 👉 https://s.shopee.com.br/xxxx

⚠️ Promoção sujeita à alteração de preço e estoque do site
```

## Rodar

```powershell
dotnet run --project src/api/MoneyHub.IA/MoneyHub.IA.Api
```

Swagger: `/swagger` (o `UseSwaggerUI` do projeto serve em `/swagger`), com o botão Authorize para o `X-Api-Key`.

## Testar com `dryRun`

`dryRun=true` executa tudo (Shopee, filtros, escolha, OpenAI), mas não reserva, não salva a frase, não envia ao WhatsApp e não marca nada como enviado. Devolve o que seria enviado.

```bash
curl -H "X-Api-Key: $CHAVE" "http://localhost:5208/api/ofertas/disparar?dryRun=true"
```

Disparo real:

```bash
curl -H "X-Api-Key: $CHAVE" "http://localhost:5208/api/ofertas/disparar"
```

Resposta (resumida): `resultado` (`Enviado`, `Simulado`, `NenhumProdutoElegivel`, `ForaDaJanela`), `produto`, `notaComercial`, `frase` (com o preço), `fraseModelo` (com `{preco}`), `mensagemFinal`, `statusEnvio`. Erros da Shopee, OpenAI ou uazapi saem como ProblemDetails com HTTP 502.

## n8n

- **Schedule Trigger** em modo Cron: `*/10 9-23 * * *` (a cada 10 minutos, das 09:00 às 23:50, 90 chamadas por dia). Para parar às 23:00, use `*/10 9-22 * * *` mais um segundo gatilho `0 23 * * *`.
- **HTTP Request**: método GET, URL `https://<seu-host>/api/ofertas/disparar`, header `X-Api-Key`, **Timeout de 120000 ms** (a primeira chamada depois que o cache expira consulta a Shopee e leva cerca de 35 s).
- Ative `Never Error`/continuar em falha apenas se quiser tratar o 502 no próprio fluxo. Não configure retry automático: um reenvio logo após falha de rede pode duplicar a mensagem.
- O fuso do n8n precisa ser `America/Sao_Paulo`. Como segurança extra, ligue `Ofertas:JanelaEnvio:Ativa`.

## Testes

```powershell
dotnet test src/api/MoneyHub.IA/MoneyHub.IA.slnx
```

Cobrem filtros, duplicados por nome, não repetição, nota comercial, variedade, substituição de `{preco}`, janela de horário, reserva concorrente (SQLite real, 25 chamadas simultâneas) e o fluxo do disparo com fakes (dryRun, falha na uazapi e na OpenAI).
