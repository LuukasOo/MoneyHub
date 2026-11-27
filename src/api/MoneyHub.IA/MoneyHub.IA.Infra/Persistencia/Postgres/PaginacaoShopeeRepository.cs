using MoneyHub.IA.Domain.Interfaces.Ofertas;
using Npgsql;

namespace MoneyHub.IA.Infra.Persistencia.Postgres
{
    public sealed class PaginacaoShopeeRepository(NpgsqlDataSource dataSource) : IPaginacaoShopeeRepository
    {
        public async Task<int> ObterUltimaPaginaAsync(CancellationToken ct)
        {
            await using var comando = dataSource.CreateCommand("SELECT ultima_pagina FROM paginacao_shopee WHERE id = 1;");

            var valor = await comando.ExecuteScalarAsync(ct);
            return valor is null or DBNull ? 0 : Convert.ToInt32(valor);
        }

        public async Task GravarUltimaPaginaAsync(int pagina, CancellationToken ct)
        {
            await using var comando = dataSource.CreateCommand("""
                INSERT INTO paginacao_shopee (id, ultima_pagina) VALUES (1, @pagina)
                ON CONFLICT (id) DO UPDATE SET ultima_pagina = EXCLUDED.ultima_pagina;
                """);
            comando.Parameters.AddWithValue("pagina", pagina);

            await comando.ExecuteNonQueryAsync(ct);
        }
    }
}
