using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Exceptions;

namespace MyFinance.IA.Domain.Services.Categoria
{
    public static class CategoriaPlanoService
    {
        public const int LimiteBasico = 5;
        public const int LimitePremium = 100;

        public static int ObterLimitePorPlano(TipoPlano tipoPlano)
        {
            switch (tipoPlano)
            {
                case TipoPlano.Basico:
                    return LimiteBasico;
                case TipoPlano.Premium:
                    return LimitePremium;
                default:
                    return LimiteBasico;
            }
        }

        public static void ValidarQuantidadeCategoriasPorPlano(TipoPlano tipoPlano, int quantidadeAtual)
        {
            int quantidadePermitida = ObterLimitePorPlano(tipoPlano);

            DomainException.When(quantidadeAtual >= quantidadePermitida, $"O plano {tipoPlano} permite cadastrar no máximo {quantidadePermitida} categorias.");
        }

        public static void ValidarQuantidadeCategoriasAtivasPorPlano(TipoPlano tipoPlano, int quantidadeAtual)
        {
            int limite = ObterLimitePorPlano(tipoPlano);

            DomainException.When(quantidadeAtual >= limite, $"O plano {tipoPlano} permite manter no máximo {limite} categorias ativas.");
        }
    }
}
