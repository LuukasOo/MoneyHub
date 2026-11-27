using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Services.Metas;

namespace MyFinance.IA.Domain.Tests.Services
{
    public class ResumoMetasTests
    {
        private static readonly Guid UsuarioId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        private static readonly DateOnly Prazo = new DateOnly(2099, 12, 31);

        private static Meta CriarMeta(decimal valorAlvo, decimal valorGuardado)
        {
            Meta meta = new Meta(UsuarioId, "Meta de teste", null, valorAlvo, Prazo, "icone", valorGuardado);
            return meta;
        }

        /// <summary>
        /// Valores do print: R$ 45.200,00 de R$ 188.500,00, 4 ativas, 0 concluídas, 24%.
        /// </summary>
        [Fact]
        public void Caso_do_print_soma_os_valores_e_conta_as_metas()
        {
            List<Meta> metas = new List<Meta>();
            metas.Add(CriarMeta(7500m, 4200m));
            metas.Add(CriarMeta(36000m, 1000m));
            metas.Add(CriarMeta(120000m, 30000m));
            metas.Add(CriarMeta(25000m, 10000m));

            ResumoMetas resumo = ResumoMetas.Calcular(metas);

            Assert.Equal(45200m, resumo.TotalGuardado);
            Assert.Equal(188500m, resumo.TotalPlanejado);
            Assert.Equal(4, resumo.QuantidadeAtivas);
            Assert.Equal(0, resumo.QuantidadeConcluidas);
            // 45.200 / 188.500 = 23,98% (a tela arredonda para 24%)
            Assert.Equal(23.98m, resumo.PercentualProgresso);
        }

        [Fact]
        public void Meta_atingida_conta_como_concluida_e_nao_como_ativa()
        {
            List<Meta> metas = new List<Meta>();
            metas.Add(CriarMeta(1000m, 1000m));
            metas.Add(CriarMeta(1000m, 200m));

            ResumoMetas resumo = ResumoMetas.Calcular(metas);

            Assert.Equal(1, resumo.QuantidadeAtivas);
            Assert.Equal(1, resumo.QuantidadeConcluidas);
            Assert.Equal(60m, resumo.PercentualProgresso);
        }

        [Fact]
        public void Sem_metas_retorna_tudo_zerado()
        {
            List<Meta> metas = new List<Meta>();

            ResumoMetas resumo = ResumoMetas.Calcular(metas);

            Assert.Equal(0m, resumo.TotalGuardado);
            Assert.Equal(0m, resumo.TotalPlanejado);
            Assert.Equal(0, resumo.QuantidadeAtivas);
            Assert.Equal(0, resumo.QuantidadeConcluidas);
            Assert.Equal(0m, resumo.PercentualProgresso);
        }
    }
}
