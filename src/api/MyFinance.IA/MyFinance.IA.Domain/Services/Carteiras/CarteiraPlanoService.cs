using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Exceptions;

namespace MyFinance.IA.Domain.Services.Carteiras
{
    /// <summary>
    /// Limite de carteiras por plano, somando todos os tipos. Básico: 1 carteira. Premium: sem limite.
    /// </summary>
    public static class CarteiraPlanoService
    {
        public const int LimiteBasico = 1;

        /// <summary>
        /// Retorna o limite de carteiras do plano, ou null quando o plano não tem limite.
        /// </summary>
        public static int? ObterLimitePorPlano(TipoPlano tipoPlano)
        {
            switch (tipoPlano)
            {
                case TipoPlano.Basico:
                    return LimiteBasico;
                case TipoPlano.Premium:
                    return null;
                default:
                    return LimiteBasico;
            }
        }

        /// <summary>
        /// Chamar antes de cadastrar uma carteira. A quantidade atual inclui as inativas.
        /// </summary>
        public static void ValidarQuantidadeCarteirasPorPlano(TipoPlano tipoPlano, int quantidadeAtual)
        {
            int? limite = ObterLimitePorPlano(tipoPlano);

            if (limite is null)
            {
                return;
            }

            DomainException.When(quantidadeAtual >= limite.Value, MontarMensagem(tipoPlano, limite.Value, "cadastrar"));
        }

        /// <summary>
        /// Chamar antes de reativar uma carteira, para não passar do limite com carteiras ativas.
        /// </summary>
        public static void ValidarQuantidadeCarteirasAtivasPorPlano(TipoPlano tipoPlano, int quantidadeAtivas)
        {
            int? limite = ObterLimitePorPlano(tipoPlano);

            if (limite is null)
            {
                return;
            }

            DomainException.When(quantidadeAtivas >= limite.Value, MontarMensagem(tipoPlano, limite.Value, "manter ativas"));
        }

        private static string MontarMensagem(TipoPlano tipoPlano, int limite, string acao)
        {
            if (limite == 1)
            {
                return $"O plano {tipoPlano} permite {acao} no máximo 1 carteira.";
            }

            return $"O plano {tipoPlano} permite {acao} no máximo {limite} carteiras.";
        }
    }
}
