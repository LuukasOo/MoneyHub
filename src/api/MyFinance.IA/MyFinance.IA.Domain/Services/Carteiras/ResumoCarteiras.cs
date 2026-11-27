using MyFinance.IA.Domain.Entidades;

namespace MyFinance.IA.Domain.Services.Carteiras
{
    /// <summary>
    /// Totais das carteiras ativas de um usuário (card "Saldo em contas").
    /// Calculado a cada leitura, nunca gravado.
    /// </summary>
    public sealed class ResumoCarteiras
    {
        /// <summary>
        /// Soma de todos os saldos, incluindo os negativos.
        /// </summary>
        public decimal SaldoTotal { get; private set; }

        /// <summary>
        /// Soma só dos saldos positivos. É a base do percentual de cada card.
        /// </summary>
        public decimal TotalSaldosPositivos { get; private set; }

        public int QuantidadeCarteiras { get; private set; }

        private ResumoCarteiras() { }

        /// <summary>
        /// Carteiras inativas são ignoradas.
        /// </summary>
        public static ResumoCarteiras Calcular(IEnumerable<Carteira> carteiras)
        {
            ResumoCarteiras resumo = new ResumoCarteiras();

            foreach (Carteira carteira in carteiras)
            {
                if (!carteira.Ativo)
                {
                    continue;
                }

                resumo.QuantidadeCarteiras = resumo.QuantidadeCarteiras + 1;
                resumo.SaldoTotal = resumo.SaldoTotal + carteira.Saldo;

                if (carteira.Saldo > 0)
                {
                    resumo.TotalSaldosPositivos = resumo.TotalSaldosPositivos + carteira.Saldo;
                }
            }

            return resumo;
        }

        /// <summary>
        /// Percentual da carteira no total (o número ao lado da barra do card).
        /// </summary>
        public decimal ParticipacaoDe(Carteira carteira)
        {
            if (!carteira.Ativo)
            {
                return 0m;
            }

            return carteira.CalcularParticipacao(TotalSaldosPositivos);
        }
    }
}
