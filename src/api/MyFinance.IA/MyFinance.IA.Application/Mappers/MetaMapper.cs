using MyFinance.IA.Application.DTOs.MetaDTO;
using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Services.Metas;

namespace MyFinance.IA.Application.Mappers
{
    /// <summary>
    /// Só copia os dados da Meta para o MetaResponse. Os cálculos ficam na entidade.
    /// </summary>
    public static class MetaMapper
    {
        /// <param name="hoje">Data de referência para os cálculos (permite testar sem depender do relógio).</param>
        public static MetaResponse ToResponse(this Meta meta, DateOnly hoje)
        {
            // Decisão de apresentação: a barra do card não passa de 100%
            decimal percentualExibido = Math.Min(100m, meta.PercentualProgresso);

            int mesesRestantes = meta.MesesRestantes(hoje);
            decimal? valorMensalNecessario = meta.ValorMensalNecessario(hoje);

            MetaResponse resposta = new MetaResponse(
                meta.Id,
                meta.Nome,
                meta.Descricao,
                meta.NomeIcone,
                meta.ValorGuardado,
                meta.ValorAlvo,
                meta.Prazo,
                percentualExibido,
                meta.ValorRestante,
                mesesRestantes,
                valorMensalNecessario);

            return resposta;
        }

        public static ResumoMetasResponse ToResponse(this ResumoMetas resumo)
        {
            // Decisão de apresentação: a barra do card não passa de 100%
            decimal percentualExibido = Math.Min(100m, resumo.PercentualProgresso);

            ResumoMetasResponse resposta = new ResumoMetasResponse(
                resumo.TotalGuardado,
                resumo.TotalPlanejado,
                resumo.QuantidadeAtivas,
                resumo.QuantidadeConcluidas,
                percentualExibido);

            return resposta;
        }

        public static IEnumerable<MetaResponse> ToResponse(this IEnumerable<Meta> metas, DateOnly hoje)
        {
            List<MetaResponse> respostas = new List<MetaResponse>();

            foreach (Meta meta in metas)
            {
                MetaResponse resposta = meta.ToResponse(hoje);
                respostas.Add(resposta);
            }

            return respostas;
        }
    }
}
