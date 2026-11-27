using MyFinance.IA.Domain.Entidades;

namespace MyFinance.IA.Domain.Services.Metas
{
    /// <summary>
    /// Totais de todas as metas de um usuário (card "Total guardado em metas").
    /// Calculado a cada leitura, nunca gravado.
    /// </summary>
    public sealed class ResumoMetas
    {
        public decimal TotalGuardado { get; private set; }
        public decimal TotalPlanejado { get; private set; }

        /// <summary>
        /// Metas que ainda não alcançaram o valor alvo.
        /// </summary>
        public int QuantidadeAtivas { get; private set; }

        /// <summary>
        /// Metas atingidas (valor guardado maior ou igual ao valor alvo).
        /// </summary>
        public int QuantidadeConcluidas { get; private set; }

        /// <summary>
        /// Percentual real (total guardado / total planejado × 100), com 2 casas.
        /// Pode passar de 100%; limitar a 100% é responsabilidade da apresentação.
        /// </summary>
        public decimal PercentualProgresso { get; private set; }

        private ResumoMetas() { }

        public static ResumoMetas Calcular(IEnumerable<Meta> metas)
        {
            ResumoMetas resumo = new ResumoMetas();

            foreach (Meta meta in metas)
            {
                resumo.TotalGuardado = resumo.TotalGuardado + meta.ValorGuardado;
                resumo.TotalPlanejado = resumo.TotalPlanejado + meta.ValorAlvo;

                if (meta.Atingida)
                {
                    resumo.QuantidadeConcluidas = resumo.QuantidadeConcluidas + 1;
                }
                else
                {
                    resumo.QuantidadeAtivas = resumo.QuantidadeAtivas + 1;
                }
            }

            resumo.PercentualProgresso = CalcularPercentual(resumo.TotalGuardado, resumo.TotalPlanejado);

            return resumo;
        }

        /// <summary>
        /// Resumo de um usuário sem metas: tudo zerado.
        /// </summary>
        public static ResumoMetas Vazio()
        {
            ResumoMetas resumo = new ResumoMetas();
            return resumo;
        }

        private static decimal CalcularPercentual(decimal totalGuardado, decimal totalPlanejado)
        {
            // Sem metas não há o que dividir
            if (totalPlanejado == 0)
            {
                return 0m;
            }

            decimal proporcao = totalGuardado / totalPlanejado;
            decimal percentual = proporcao * 100;

            return Math.Round(percentual, 2);
        }
    }
}
