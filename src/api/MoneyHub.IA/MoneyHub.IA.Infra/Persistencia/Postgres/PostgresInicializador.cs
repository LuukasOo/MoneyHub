using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace MoneyHub.IA.Infra.Persistencia.Postgres
{
    /// <summary>
    /// Cria as tabelas e índices no Postgres (Supabase) se não existirem, na subida da aplicação.
    /// O script é idempotente (CREATE ... IF NOT EXISTS), então rodar de novo não altera dados.
    /// </summary>
    public sealed class PostgresInicializador(NpgsqlDataSource dataSource, ILogger<PostgresInicializador> logger) : IHostedService
    {
        public const string Script = """
            CREATE TABLE IF NOT EXISTS ofertas_salvas (
                item_id             text          PRIMARY KEY,
                nome                text          NULL,
                preco               numeric(12,2) NULL,
                desconto_percentual integer       NULL,
                url_imagem          text          NULL,
                link_afiliado       text          NULL,
                status              smallint      NOT NULL CHECK (status IN (1, 2)),
                criada_em           timestamptz   NOT NULL,
                enviado_em          timestamptz   NULL
            );
            CREATE INDEX IF NOT EXISTS ix_ofertas_salvas_status ON ofertas_salvas (status, criada_em);
            CREATE TABLE IF NOT EXISTS paginacao_shopee (
                id            integer PRIMARY KEY CHECK (id = 1),
                ultima_pagina integer NOT NULL
            );
            """;

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await InicializarAsync(cancellationToken);
            logger.LogInformation("Banco Postgres (Supabase) inicializado.");
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public async Task InicializarAsync(CancellationToken ct)
        {
            await using var comando = dataSource.CreateCommand(Script);
            await comando.ExecuteNonQueryAsync(ct);
        }
    }
}
