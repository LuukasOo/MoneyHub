using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Services.Carteiras;

namespace MyFinance.IA.Domain.Tests.Services
{
    public class CarteiraPlanoServiceTests
    {
        [Fact]
        public void Basico_tem_limite_de_uma_carteira_e_premium_nao_tem_limite()
        {
            Assert.Equal(1, CarteiraPlanoService.ObterLimitePorPlano(TipoPlano.Basico));
            Assert.Null(CarteiraPlanoService.ObterLimitePorPlano(TipoPlano.Premium));
        }

        [Fact]
        public void Basico_sem_carteiras_pode_cadastrar_a_primeira()
        {
            CarteiraPlanoService.ValidarQuantidadeCarteirasPorPlano(TipoPlano.Basico, 0);
        }

        [Fact]
        public void Basico_com_uma_carteira_nao_pode_cadastrar_outra()
        {
            DomainException excecao = Assert.Throws<DomainException>(() =>
                CarteiraPlanoService.ValidarQuantidadeCarteirasPorPlano(TipoPlano.Basico, 1));

            Assert.Equal("O plano Basico permite cadastrar no máximo 1 carteira.", excecao.Message);
        }

        [Fact]
        public void Basico_com_uma_carteira_ativa_nao_pode_reativar_outra()
        {
            DomainException excecao = Assert.Throws<DomainException>(() =>
                CarteiraPlanoService.ValidarQuantidadeCarteirasAtivasPorPlano(TipoPlano.Basico, 1));

            Assert.Equal("O plano Basico permite manter ativas no máximo 1 carteira.", excecao.Message);
        }

        [Fact]
        public void Premium_pode_cadastrar_e_reativar_sem_limite()
        {
            CarteiraPlanoService.ValidarQuantidadeCarteirasPorPlano(TipoPlano.Premium, 1000);
            CarteiraPlanoService.ValidarQuantidadeCarteirasAtivasPorPlano(TipoPlano.Premium, 1000);
        }
    }
}
