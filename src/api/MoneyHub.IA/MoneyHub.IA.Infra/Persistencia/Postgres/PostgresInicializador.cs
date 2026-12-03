using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace MoneyHub.IA.Infra.Persistencia.Postgres
{
    /// <summary>
    /// Cria as tabelas e índices no Postgres (Supabase) se não existirem, na subida da aplicação.
    /// O script é idempotente (CREATE ... IF NOT EXISTS), então rodar de novo não altera dados.
    /// As colunas de data são timestamp (sem fuso) gravadas no horário de Brasília (America/Sao_Paulo);
    /// o repositório converte de/para instantes (DateTimeOffset) na ida e na volta.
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
                criada_em           timestamp     NOT NULL,
                enviado_em          timestamp     NULL
            );
            CREATE INDEX IF NOT EXISTS ix_ofertas_salvas_status ON ofertas_salvas (status, criada_em);
            CREATE TABLE IF NOT EXISTS paginacao_shopee (
                id            integer PRIMARY KEY CHECK (id = 1),
                ultima_pagina integer NOT NULL
            );
            ALTER TABLE ofertas_salvas ADD COLUMN IF NOT EXISTS categoria_id integer NULL;
            DO $$
            BEGIN
                IF EXISTS (SELECT 1 FROM information_schema.columns
                           WHERE table_name = 'ofertas_salvas' AND column_name = 'criada_em' AND data_type = 'timestamp with time zone') THEN
                    ALTER TABLE ofertas_salvas
                        ALTER COLUMN criada_em  TYPE timestamp USING criada_em  AT TIME ZONE 'America/Sao_Paulo',
                        ALTER COLUMN enviado_em TYPE timestamp USING enviado_em AT TIME ZONE 'America/Sao_Paulo';
                END IF;
            END $$;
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
