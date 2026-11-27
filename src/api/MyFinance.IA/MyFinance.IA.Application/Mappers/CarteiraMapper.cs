using MyFinance.IA.Application.DTOs.CarteiraDTO;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Services.Carteiras;

namespace MyFinance.IA.Application.Mappers
{
    /// <summary>
    /// Só copia os dados da Carteira para os responses. Os cálculos ficam no Domain.
    /// </summary>
    public static class CarteiraMapper
    {
        /// <param name="resumo">Resumo das carteiras do usuário, usado para calcular a participação no total.</param>
        public static CarteiraResponse ToResponse(this Carteira carteira, ResumoCarteiras resumo)
        {
            decimal participacao = resumo.ParticipacaoDe(carteira);

            CarteiraResponse resposta = new CarteiraResponse(
                carteira.Id,
                carteira.Nome,
                carteira.Tipo,
                carteira.Instituicao,
                carteira.Agencia,
                carteira.NumeroConta,
                carteira.Saldo,
                participacao,
                carteira.Ativo);

            return resposta;
        }

        public static IEnumerable<CarteiraResponse> ToResponse(this IEnumerable<Carteira> carteiras, ResumoCarteiras resumo)
        {
            List<CarteiraResponse> respostas = new List<CarteiraResponse>();

            foreach (Carteira carteira in carteiras)
            {
                CarteiraResponse resposta = carteira.ToResponse(resumo);
                respostas.Add(resposta);
            }

            return respostas;
        }

        public static ResumoCarteirasResponse ToResponse(this ResumoCarteiras resumo)
        {
            ResumoCarteirasResponse resposta = new ResumoCarteirasResponse(
                resumo.SaldoTotal,
                resumo.QuantidadeCarteiras);

            return resposta;
        }
    }
}
