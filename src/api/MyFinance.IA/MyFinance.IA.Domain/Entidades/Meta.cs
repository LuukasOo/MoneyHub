using MyFinance.IA.Domain.Exceptions;

namespace MyFinance.IA.Domain.Entidades
{
    public class Meta
    {
        public const int NomeMinLength = 2;
        public const int NomeMaxLength = 100;
        public const int DescricaoMaxLength = 300;
        public const int NomeIconeMinLength = 2;
        public const int NomeIconeMaxLength = 80;

        public Guid Id { get; private set; }
        public Guid UsuarioId { get; private set; }
        public string Nome { get; private set; } = string.Empty;
        public string? Descricao { get; private set; }
        public decimal ValorAlvo { get; private set; }
        public decimal ValorGuardado { get; private set; }
        public DateOnly Prazo { get; private set; }
        public string NomeIcone { get; private set; } = string.Empty;
        public DateTime DataCriacao { get; private set; }
        public DateTime? DataAtualizacao { get; private set; }

        /// <summary>
        /// Percentual real (valor guardado / valor alvo × 100), com 2 casas.
        /// Pode passar de 100%; limitar a 100% é responsabilidade da apresentação.
        /// Calculado, não é gravado no banco.
        /// </summary>
        public decimal PercentualProgresso
        {
            get
            {
                decimal proporcao = ValorGuardado / ValorAlvo;
                decimal percentual = proporcao * 100;

                return Math.Round(percentual, 2);
            }
        }

        /// <summary>
        /// A meta é atingida quando o valor guardado alcança o valor alvo. Calculado, não é gravado.
        /// </summary>
        public bool Atingida
        {
            get
            {
                return ValorGuardado >= ValorAlvo;
            }
        }

        /// <summary>
        /// Quanto falta para chegar ao valor alvo. Nunca é negativo. Calculado, não é gravado.
        /// </summary>
        public decimal ValorRestante
        {
            get
            {
                decimal diferenca = ValorAlvo - ValorGuardado;

                if (diferenca < 0)
                {
                    return 0m;
                }

                return diferenca;
            }
        }

        // Usado pelo EF Core
        private Meta() { }

        public Meta(
            Guid usuarioId,
            string nome,
            string? descricao,
            decimal valorAlvo,
            DateOnly prazo,
            string nomeIcone,
            decimal valorGuardado = 0)
        {
            DomainException.When(usuarioId == Guid.Empty, "O usuário da meta é obrigatório.");
            Validar(nome, descricao, valorAlvo, valorGuardado, nomeIcone);
            ValidarPrazoNovo(prazo);

            Id = Guid.NewGuid();
            UsuarioId = usuarioId;
            Nome = nome.Trim();
            Descricao = TratarDescricao(descricao);
            ValorAlvo = valorAlvo;
            ValorGuardado = valorGuardado;
            Prazo = prazo;
            NomeIcone = nomeIcone.Trim();
            DataCriacao = DateTime.UtcNow;
        }

        /// <summary>
        /// Atualiza os dados da meta. Id, UsuarioId e DataCriacao são preservados.
        /// </summary>
        public void Atualizar(
            string nome,
            string? descricao,
            decimal valorAlvo,
            decimal valorGuardado,
            DateOnly prazo,
            string nomeIcone)
        {
            Validar(nome, descricao, valorAlvo, valorGuardado, nomeIcone);

            // Uma meta vencida continua editável; só um prazo novo precisa ser hoje ou depois
            if (prazo != Prazo)
            {
                ValidarPrazoNovo(prazo);
            }

            Nome = nome.Trim();
            Descricao = TratarDescricao(descricao);
            ValorAlvo = valorAlvo;
            ValorGuardado = valorGuardado;
            Prazo = prazo;
            NomeIcone = nomeIcone.Trim();
            DataAtualizacao = DateTime.UtcNow;
        }

        public void AdicionarAporte(decimal valor)
        {
            DomainException.When(valor <= 0, "O valor do aporte deve ser maior que zero.");

            ValorGuardado += valor;
            DataAtualizacao = DateTime.UtcNow;
        }

        public void RetirarValor(decimal valor)
        {
            DomainException.When(valor <= 0, "O valor da retirada deve ser maior que zero.");
            DomainException.When(valor > ValorGuardado, "O valor da retirada não pode ser maior que o valor guardado na meta.");

            ValorGuardado -= valor;
            DataAtualizacao = DateTime.UtcNow;
        }

        public bool PertenceAo(Guid usuarioId)
        {
            return UsuarioId == usuarioId;
        }

        /// <summary>
        /// Meses completos entre hoje e o prazo. Ex.: 13/11/2026 até 28/03/2027 = 4.
        /// Prazo vencido ou igual a hoje = 0.
        /// </summary>
        public int MesesRestantes(DateOnly hoje)
        {
            if (Prazo <= hoje)
            {
                return 0;
            }

            int diferencaDeAnos = Prazo.Year - hoje.Year;
            int diferencaDeMeses = Prazo.Month - hoje.Month;
            int meses = (diferencaDeAnos * 12) + diferencaDeMeses;

            // O último mês só conta se já tiver sido completado
            if (Prazo.Day < hoje.Day)
            {
                meses = meses - 1;
            }

            if (meses < 0)
            {
                return 0;
            }

            return meses;
        }

        /// <summary>
        /// Quanto guardar por mês para chegar ao alvo no prazo.
        /// Meta atingida = 0. Prazo vencido = null.
        /// Menos de 1 mês até o prazo = o valor restante inteiro.
        /// </summary>
        public decimal? ValorMensalNecessario(DateOnly hoje)
        {
            decimal valorRestante = ValorRestante;

            if (valorRestante == 0)
            {
                return 0m;
            }

            // Prazo vencido: não há mais meses para dividir
            if (Prazo < hoje)
            {
                return null;
            }

            int mesesRestantes = MesesRestantes(hoje);
            int mesesParaDividir = Math.Max(1, mesesRestantes);
            decimal valorPorMes = valorRestante / mesesParaDividir;

            return Math.Round(valorPorMes, 2, MidpointRounding.AwayFromZero);
        }

        private static void Validar(string nome, string? descricao, decimal valorAlvo, decimal valorGuardado, string nomeIcone)
        {
            DomainException.When(string.IsNullOrWhiteSpace(nome), "O nome da meta é obrigatório.");

            string nomeTratado = nome.Trim();
            DomainException.When(nomeTratado.Length < NomeMinLength, $"O nome da meta deve ter no mínimo {NomeMinLength} caracteres.");
            DomainException.When(nomeTratado.Length > NomeMaxLength, $"O nome da meta deve ter no máximo {NomeMaxLength} caracteres.");

            DomainException.When(descricao?.Trim().Length > DescricaoMaxLength, $"A descrição da meta deve ter no máximo {DescricaoMaxLength} caracteres.");

            DomainException.When(valorAlvo <= 0, "O valor alvo da meta deve ser maior que zero.");
            DomainException.When(valorGuardado < 0, "O valor guardado da meta não pode ser negativo.");

            DomainException.When(string.IsNullOrWhiteSpace(nomeIcone), "O nome do ícone da meta é obrigatório.");

            string nomeIconeTratado = nomeIcone.Trim();
            DomainException.When(nomeIconeTratado.Length < NomeIconeMinLength || nomeIconeTratado.Length > NomeIconeMaxLength,
                $"O nome do ícone da meta deve ter entre {NomeIconeMinLength} e {NomeIconeMaxLength} caracteres.");
        }

        private static void ValidarPrazoNovo(DateOnly prazo)
        {
            DomainException.When(prazo == default, "O prazo da meta é obrigatório.");
            DomainException.When(prazo < DateOnly.FromDateTime(DateTime.Today), "O prazo da meta não pode ser uma data passada.");
        }

        // Descrição vazia ou só com espaços vira null
        private static string? TratarDescricao(string? descricao)
        {
            if (string.IsNullOrWhiteSpace(descricao))
            {
                return null;
            }

            return descricao.Trim();
        }
    }
}
