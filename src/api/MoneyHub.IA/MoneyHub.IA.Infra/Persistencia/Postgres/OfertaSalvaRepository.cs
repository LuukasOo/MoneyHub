using MoneyHub.IA.Domain.Interfaces.Ofertas;
using MoneyHub.IA.Domain.Ofertas;
using Npgsql;

namespace MoneyHub.IA.Infra.Persistencia.Postgres
{
    public sealed class OfertaSalvaRepository(NpgsqlDataSource dataSource) : IOfertaSalvaRepository
    {
        public async Task SalvarNovasAsync(IEnumerable<OfertaSalva> ofertas, CancellationToken ct)
        {
            await using var conexao = await dataSource.OpenConnectionAsync(ct);
            await using var transacao = await conexao.BeginTransactionAsync(ct);

            foreach (var oferta in ofertas)
                await InserirAsync(oferta, conexao, transacao, ct);

            await transacao.CommitAsync(ct);
        }

        public async Task<bool> SalvarAsync(OfertaSalva oferta, CancellationToken ct)
        {
            await using var conexao = await dataSource.OpenConnectionAsync(ct);
            return await InserirAsync(oferta, conexao, null, ct) > 0;
        }

        private static async Task<int> InserirAsync(OfertaSalva oferta, NpgsqlConnection conexao, NpgsqlTransaction? transacao, CancellationToken ct)
        {
            await using var comando = new NpgsqlCommand("""
                INSERT INTO ofertas_salvas (item_id, nome, preco, desconto_percentual, url_imagem, link_afiliado, status, criada_em, categoria_id)
                VALUES (@item, @nome, @preco, @desconto, @imagem, @link, @status, (@criada AT TIME ZONE 'America/Sao_Paulo'), @categoria)
                ON CONFLICT (item_id) DO NOTHING;
                """, conexao, transacao);
            comando.Parameters.AddWithValue("item", oferta.ItemId);
            comando.Parameters.AddWithValue("nome", (object?)oferta.Nome ?? DBNull.Value);
            comando.Parameters.AddWithValue("preco", (object?)oferta.Preco ?? DBNull.Value);
            comando.Parameters.AddWithValue("desconto", (object?)oferta.DescontoPercentual ?? DBNull.Value);
            comando.Parameters.AddWithValue("imagem", (object?)oferta.UrlImagem ?? DBNull.Value);
            comando.Parameters.AddWithValue("link", (object?)oferta.LinkAfiliado ?? DBNull.Value);
            comando.Parameters.AddWithValue("status", (short)oferta.Status);
            comando.Parameters.AddWithValue("criada", oferta.CriadaEm.ToUniversalTime());
            comando.Parameters.AddWithValue("categoria", (object?)oferta.CategoriaId ?? DBNull.Value);

            return await comando.ExecuteNonQueryAsync(ct);
        }

        public async Task<int> ContarGravadasEntreAsync(DateTimeOffset inicio, DateTimeOffset fim, CancellationToken ct)
        {
            await using var comando = dataSource.CreateCommand("SELECT COUNT(*) FROM ofertas_salvas WHERE criada_em BETWEEN (@inicio AT TIME ZONE 'America/Sao_Paulo') AND (@fim AT TIME ZONE 'America/Sao_Paulo');");
            comando.Parameters.AddWithValue("inicio", inicio.ToUniversalTime());
            comando.Parameters.AddWithValue("fim", fim.ToUniversalTime());

            return Convert.ToInt32(await comando.ExecuteScalarAsync(ct));
        }

        public async Task<IReadOnlyList<string>> ListarNomesGravadasEntreAsync(DateTimeOffset inicio, DateTimeOffset fim, CancellationToken ct)
        {
            await using var comando = dataSource.CreateCommand("SELECT nome FROM ofertas_salvas WHERE nome IS NOT NULL AND criada_em BETWEEN (@inicio AT TIME ZONE 'America/Sao_Paulo') AND (@fim AT TIME ZONE 'America/Sao_Paulo');");
            comando.Parameters.AddWithValue("inicio", inicio.ToUniversalTime());
            comando.Parameters.AddWithValue("fim", fim.ToUniversalTime());

            var nomes = new List<string>();
            await using var leitor = await comando.ExecuteReaderAsync(ct);
            while (await leitor.ReadAsync(ct))
                nomes.Add(leitor.GetString(0));

            return nomes;
        }

        public async Task MarcarEnviadaAsync(string itemId, DateTimeOffset enviadoEm, CancellationToken ct)
        {
            await using var comando = dataSource.CreateCommand("UPDATE ofertas_salvas SET status = @status, enviado_em = (@enviado AT TIME ZONE 'America/Sao_Paulo') WHERE item_id = @item;");
            comando.Parameters.AddWithValue("status", (short)StatusOferta.Enviado);
            comando.Parameters.AddWithValue("enviado", enviadoEm.ToUniversalTime());
            comando.Parameters.AddWithValue("item", itemId);

            await comando.ExecuteNonQueryAsync(ct);
        }

        public async Task<int> ApagarEnviadasAntesDeAsync(DateTimeOffset corte, CancellationToken ct)
        {
            await using var comando = dataSource.CreateCommand("""
                DELETE FROM ofertas_salvas
                WHERE status = @enviado
                  AND enviado_em IS NOT NULL
                  AND enviado_em < (@corte AT TIME ZONE 'America/Sao_Paulo');
                """);
            comando.Parameters.AddWithValue("enviado", (short)StatusOferta.Enviado);
            comando.Parameters.AddWithValue("corte", corte.ToUniversalTime());

            return await comando.ExecuteNonQueryAsync(ct);
        }

        public async Task<int> ContarPendentesAsync(DateTimeOffset criadasDesde, CancellationToken ct)
        {
            // Mesmos critérios de ObterProximaParaEnvioAsync: só conta o que de fato pode ser enviado
            await using var comando = dataSource.CreateCommand("""
                SELECT COUNT(*) FROM ofertas_salvas
                WHERE status = @aguardando AND enviado_em IS NULL
                  AND criada_em >= (@desde AT TIME ZONE 'America/Sao_Paulo')
                  AND nome IS NOT NULL AND preco IS NOT NULL AND link_afiliado IS NOT NULL;
                """);
            comando.Parameters.AddWithValue("aguardando", (short)StatusOferta.Aguardando);
            comando.Parameters.AddWithValue("desde", criadasDesde.ToUniversalTime());

            return Convert.ToInt32(await comando.ExecuteScalarAsync(ct));
        }

        public async Task<int> ApagarPendentesAntesDeAsync(DateTimeOffset corte, CancellationToken ct)
        {
            await using var comando = dataSource.CreateCommand("""
                DELETE FROM ofertas_salvas
                WHERE status = @aguardando AND enviado_em IS NULL
                  AND criada_em < (@corte AT TIME ZONE 'America/Sao_Paulo');
                """);
            comando.Parameters.AddWithValue("aguardando", (short)StatusOferta.Aguardando);
            comando.Parameters.AddWithValue("corte", corte.ToUniversalTime());

            return await comando.ExecuteNonQueryAsync(ct);
        }

        public async Task<OfertaSalva?> ObterProximaParaEnvioAsync(DateTimeOffset criadasDesde, CancellationToken ct)
        {
            // Rodízio de categorias: prioriza a categoria enviada há mais tempo (ou nunca enviada).
            // Se só houver pendentes de uma categoria, ela continua sendo enviada.
            await using var comando = dataSource.CreateCommand("""
                SELECT o.item_id, o.nome, o.preco, o.desconto_percentual, o.url_imagem, o.link_afiliado, o.status,
                       o.criada_em  AT TIME ZONE 'America/Sao_Paulo',
                       o.enviado_em AT TIME ZONE 'America/Sao_Paulo',
                       o.categoria_id
                FROM ofertas_salvas o
                WHERE o.status = @aguardando
                  AND o.criada_em >= (@desde AT TIME ZONE 'America/Sao_Paulo')
                  AND o.nome IS NOT NULL AND o.preco IS NOT NULL AND o.link_afiliado IS NOT NULL
                ORDER BY (SELECT MAX(e.enviado_em)
                          FROM ofertas_salvas e
                          WHERE e.status = @enviado AND e.categoria_id IS NOT DISTINCT FROM o.categoria_id) ASC NULLS FIRST,
                         o.criada_em
                LIMIT 1;
                """);
            comando.Parameters.AddWithValue("aguardando", (short)StatusOferta.Aguardando);
            comando.Parameters.AddWithValue("enviado", (short)StatusOferta.Enviado);
            comando.Parameters.AddWithValue("desde", criadasDesde.ToUniversalTime());

            await using var leitor = await comando.ExecuteReaderAsync(ct);
            if (!await leitor.ReadAsync(ct))
                return null;

            return new OfertaSalva(
                leitor.GetString(0),
                leitor.IsDBNull(1) ? null : leitor.GetString(1),
                leitor.IsDBNull(2) ? null : leitor.GetDecimal(2),
                leitor.IsDBNull(3) ? null : leitor.GetInt32(3),
                leitor.IsDBNull(4) ? null : leitor.GetString(4),
                leitor.IsDBNull(5) ? null : leitor.GetString(5),
                (StatusOferta)leitor.GetInt16(6),
                leitor.GetFieldValue<DateTimeOffset>(7),
                leitor.IsDBNull(8) ? null : leitor.GetFieldValue<DateTimeOffset>(8),
                leitor.IsDBNull(9) ? null : leitor.GetInt32(9));
        }
    }
}
