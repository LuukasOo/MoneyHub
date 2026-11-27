using MyFinance.IA.Domain.Entidades;

namespace MyFinance.IA.Domain.Tests.Entidades
{
    /// <summary>
    /// Cálculos do card de meta: ValorRestante, MesesRestantes e ValorMensalNecessario.
    /// O construtor da Meta não aceita prazo passado em relação ao relógio real,
    /// por isso os cenários genéricos usam datas em 2098/2099 e passam "hoje" como parâmetro.
    /// </summary>
    public class MetaCalculosTests
    {
        private static readonly Guid UsuarioId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        private static Meta CriarMeta(decimal valorAlvo, decimal valorGuardado, DateOnly prazo)
        {
            Meta meta = new Meta(UsuarioId, "Meta de teste", null, valorAlvo, prazo, "icone", valorGuardado);
            return meta;
        }

        [Fact]
        public void Prazo_vencido_retorna_zero_meses_e_valor_mensal_nulo()
        {
            DateOnly prazo = new DateOnly(2099, 3, 10);
            DateOnly hoje = new DateOnly(2099, 3, 11);
            Meta meta = CriarMeta(1000m, 200m, prazo);

            Assert.Equal(800m, meta.ValorRestante);
            Assert.Equal(0, meta.MesesRestantes(hoje));
            Assert.Null(meta.ValorMensalNecessario(hoje));
        }

        [Fact]
        public void Prazo_igual_a_hoje_retorna_zero_meses_e_o_valor_restante_inteiro()
        {
            DateOnly prazo = new DateOnly(2099, 3, 10);
            DateOnly hoje = new DateOnly(2099, 3, 10);
            Meta meta = CriarMeta(1000m, 200m, prazo);

            Assert.Equal(0, meta.MesesRestantes(hoje));
            Assert.Equal(800m, meta.ValorMensalNecessario(hoje));
        }

        [Fact]
        public void Menos_de_um_mes_ate_o_prazo_retorna_zero_meses_e_o_valor_restante_inteiro()
        {
            // De 20/02 a 10/03 o mês ainda não foi completado
            DateOnly prazo = new DateOnly(2099, 3, 10);
            DateOnly hoje = new DateOnly(2099, 2, 20);
            Meta meta = CriarMeta(1000m, 200m, prazo);

            Assert.Equal(0, meta.MesesRestantes(hoje));
            Assert.Equal(800m, meta.ValorMensalNecessario(hoje));
        }

        [Fact]
        public void Meta_atingida_retorna_valor_restante_e_valor_mensal_zero()
        {
            DateOnly prazo = new DateOnly(2099, 6, 1);
            DateOnly hoje = new DateOnly(2099, 1, 1);
            Meta meta = CriarMeta(7500m, 8000m, prazo);

            Assert.True(meta.Atingida);
            Assert.Equal(0m, meta.ValorRestante);
            Assert.Equal(0m, meta.ValorMensalNecessario(hoje));
            // O percentual real passa de 100%; o limite é aplicado só no MetaMapper
            Assert.Equal(106.67m, meta.PercentualProgresso);
        }

        [Fact]
        public void Virada_de_ano_conta_os_meses_corretamente()
        {
            DateOnly hoje = new DateOnly(2098, 12, 20);
            Meta metaComDiaMaior = CriarMeta(1000m, 0m, new DateOnly(2099, 2, 25));
            Meta metaComDiaMenor = CriarMeta(1000m, 0m, new DateOnly(2099, 2, 10));

            // 20/12/2098 até 25/02/2099 = 2 meses completos
            Assert.Equal(2, metaComDiaMaior.MesesRestantes(hoje));
            Assert.Equal(500m, metaComDiaMaior.ValorMensalNecessario(hoje));

            // 20/12/2098 até 10/02/2099 = 1 mês completo
            Assert.Equal(1, metaComDiaMenor.MesesRestantes(hoje));
            Assert.Equal(1000m, metaComDiaMenor.ValorMensalNecessario(hoje));
        }

        [Fact]
        public void Valor_mensal_arredonda_para_duas_casas()
        {
            DateOnly hoje = new DateOnly(2099, 1, 1);
            Meta meta = CriarMeta(100m, 0m, new DateOnly(2099, 4, 1));

            // 100 / 3 = 33,333...
            Assert.Equal(3, meta.MesesRestantes(hoje));
            Assert.Equal(33.33m, meta.ValorMensalNecessario(hoje));
        }

        /// <remarks>
        /// Usa as datas reais do print. Funciona enquanto 28/07/2027 não for uma data passada,
        /// porque o construtor da Meta valida o prazo contra o relógio.
        /// </remarks>
        [Fact]
        public void Caso_do_print_8_meses_faltam_35500_e_valor_mensal_4437_50()
        {
            DateOnly hoje = new DateOnly(2026, 11, 13);
            DateOnly prazo = new DateOnly(2027, 7, 28);
            Meta meta = CriarMeta(36000m, 500m, prazo);

            Assert.Equal(8, meta.MesesRestantes(hoje));
            Assert.Equal(35500m, meta.ValorRestante);
            Assert.Equal(4437.50m, meta.ValorMensalNecessario(hoje));
        }

        /// <remarks>
        /// Card da imagem anterior: confirma que a refatoração produz os mesmos números de antes.
        /// </remarks>
        [Fact]
        public void Caso_do_card_anterior_4_meses_faltam_3300_e_valor_mensal_825()
        {
            DateOnly hoje = new DateOnly(2026, 11, 13);
            DateOnly prazo = new DateOnly(2027, 3, 28);
            Meta meta = CriarMeta(7500m, 4200m, prazo);

            Assert.Equal(56m, meta.PercentualProgresso);
            Assert.Equal(4, meta.MesesRestantes(hoje));
            Assert.Equal(3300m, meta.ValorRestante);
            Assert.Equal(825m, meta.ValorMensalNecessario(hoje));
        }
    }
}
