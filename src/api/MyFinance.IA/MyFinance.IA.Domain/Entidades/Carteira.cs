using System.Text.RegularExpressions;
using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Exceptions;

namespace MyFinance.IA.Domain.Entidades
{
    /// <summary>
    /// Onde o usuário guarda dinheiro: dinheiro em espécie ou conta corrente.
    /// O saldo é informado na criação e, depois disso, só muda por transações.
    /// </summary>
    public partial class Carteira
    {
        public const int NomeMinLength = 2;
        public const int NomeMaxLength = 50;
        public const int InstituicaoMinLength = 2;
        public const int InstituicaoMaxLength = 100;
        public const int AgenciaMaxLength = 10;
        public const int NumeroContaMaxLength = 20;

        public Guid Id { get; private set; }
        public Guid UsuarioId { get; private set; }
        public string Nome { get; private set; } = string.Empty;

        /// <summary>
        /// Definido na criação e não muda depois.
        /// </summary>
        public TipoCarteira Tipo { get; private set; }

        /// <summary>
        /// Só conta corrente. Obrigatória nesse tipo (ex.: "Nu Pagamentos").
        /// </summary>
        public string? Instituicao { get; private set; }

        /// <summary>
        /// Só conta corrente. Opcional.
        /// </summary>
        public string? Agencia { get; private set; }

        /// <summary>
        /// Só conta corrente. Opcional. Dígitos e um hífen antes do dígito verificador (ex.: "84213-7").
        /// </summary>
        public string? NumeroConta { get; private set; }

        /// <summary>
        /// Conta corrente pode ficar negativa (cheque especial). Dinheiro nunca fica negativo.
        /// </summary>
        public decimal Saldo { get; private set; }

        public bool Ativo { get; private set; }
        public DateTime DataCriacao { get; private set; }
        public DateTime? DataAtualizacao { get; private set; }

        // Usado pelo EF Core
        private Carteira() { }

        public Carteira(
            Guid usuarioId,
            string nome,
            TipoCarteira tipo,
            string? instituicao,
            string? agencia,
            string? numeroConta,
            decimal saldoInicial = 0)
        {
            DomainException.When(usuarioId == Guid.Empty, "O usuário da carteira é obrigatório.");
            DomainException.When(!Enum.IsDefined(tipo), "O tipo da carteira é inválido.");
            Validar(nome, tipo, instituicao, agencia, numeroConta);

            if (!PermiteSaldoNegativo(tipo))
            {
                DomainException.When(saldoInicial < 0, "O saldo inicial de uma carteira de dinheiro não pode ser negativo.");
            }

            Id = Guid.NewGuid();
            UsuarioId = usuarioId;
            Nome = nome.Trim();
            Tipo = tipo;
            Instituicao = TratarOpcional(instituicao);
            Agencia = TratarOpcional(agencia);
            NumeroConta = TratarOpcional(numeroConta);
            Saldo = saldoInicial;
            Ativo = true;
            DataCriacao = DateTime.UtcNow;
        }

        /// <summary>
        /// Atualiza os dados cadastrais. Tipo, saldo, Id, UsuarioId e DataCriacao são preservados.
        /// </summary>
        public void Atualizar(string nome, string? instituicao, string? agencia, string? numeroConta)
        {
            Validar(nome, Tipo, instituicao, agencia, numeroConta);

            Nome = nome.Trim();
            Instituicao = TratarOpcional(instituicao);
            Agencia = TratarOpcional(agencia);
            NumeroConta = TratarOpcional(numeroConta);
            DataAtualizacao = DateTime.UtcNow;
        }

        /// <summary>
        /// Entrada de dinheiro. Para uso exclusivo do fluxo de transações.
        /// </summary>
        public void Creditar(decimal valor)
        {
            DomainException.When(!Ativo, "Não é possível movimentar uma carteira inativa.");
            DomainException.When(valor <= 0, "O valor do crédito deve ser maior que zero.");

            Saldo = Saldo + valor;
            DataAtualizacao = DateTime.UtcNow;
        }

        /// <summary>
        /// Saída de dinheiro. Para uso exclusivo do fluxo de transações.
        /// Conta corrente pode ficar negativa; dinheiro não pode gastar mais do que tem.
        /// </summary>
        public void Debitar(decimal valor)
        {
            DomainException.When(!Ativo, "Não é possível movimentar uma carteira inativa.");
            DomainException.When(valor <= 0, "O valor do débito deve ser maior que zero.");

            if (!PermiteSaldoNegativo(Tipo))
            {
                DomainException.When(valor > Saldo, "Saldo em dinheiro insuficiente.");
            }

            Saldo = Saldo - valor;
            DataAtualizacao = DateTime.UtcNow;
        }

        public void Inativar()
        {
            DomainException.When(!Ativo, "A carteira já está inativa.");

            Ativo = false;
            DataAtualizacao = DateTime.UtcNow;
        }

        public void Ativar()
        {
            DomainException.When(Ativo, "A carteira já está ativa.");

            Ativo = true;
            DataAtualizacao = DateTime.UtcNow;
        }

        public bool PertenceAo(Guid usuarioId)
        {
            return UsuarioId == usuarioId;
        }

        /// <summary>
        /// Percentual que o saldo desta carteira representa do total positivo do usuário, com 2 casas.
        /// Saldo zero ou negativo = 0.
        /// </summary>
        public decimal CalcularParticipacao(decimal totalSaldosPositivos)
        {
            if (Saldo <= 0)
            {
                return 0m;
            }

            if (totalSaldosPositivos <= 0)
            {
                return 0m;
            }

            decimal proporcao = Saldo / totalSaldosPositivos;
            decimal percentual = proporcao * 100;

            return Math.Round(percentual, 2);
        }

        /// <summary>
        /// Tipos que têm instituição, agência e número de conta.
        /// </summary>
        public static bool TemDadosBancarios(TipoCarteira tipo)
        {
            if (tipo == TipoCarteira.ContaCorrente)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Só conta corrente aceita saldo negativo (cheque especial).
        /// </summary>
        public static bool PermiteSaldoNegativo(TipoCarteira tipo)
        {
            if (tipo == TipoCarteira.ContaCorrente)
            {
                return true;
            }

            return false;
        }

        private static void Validar(string nome, TipoCarteira tipo, string? instituicao, string? agencia, string? numeroConta)
        {
            DomainException.When(string.IsNullOrWhiteSpace(nome), "O nome da carteira é obrigatório.");

            string nomeTratado = nome.Trim();
            DomainException.When(nomeTratado.Length < NomeMinLength, $"O nome da carteira deve ter no mínimo {NomeMinLength} caracteres.");
            DomainException.When(nomeTratado.Length > NomeMaxLength, $"O nome da carteira deve ter no máximo {NomeMaxLength} caracteres.");

            string? instituicaoTratada = TratarOpcional(instituicao);
            string? agenciaTratada = TratarOpcional(agencia);
            string? numeroContaTratado = TratarOpcional(numeroConta);

            if (!TemDadosBancarios(tipo))
            {
                bool informouDadosBancarios = instituicaoTratada is not null || agenciaTratada is not null || numeroContaTratado is not null;
                DomainException.When(informouDadosBancarios, "Carteira de dinheiro não tem instituição, agência nem número de conta.");
                return;
            }

            DomainException.When(instituicaoTratada is null, "A instituição é obrigatória para conta corrente.");
            DomainException.When(instituicaoTratada!.Length < InstituicaoMinLength, $"A instituição deve ter no mínimo {InstituicaoMinLength} caracteres.");
            DomainException.When(instituicaoTratada.Length > InstituicaoMaxLength, $"A instituição deve ter no máximo {InstituicaoMaxLength} caracteres.");

            if (agenciaTratada is not null)
            {
                DomainException.When(agenciaTratada.Length > AgenciaMaxLength, $"A agência deve ter no máximo {AgenciaMaxLength} caracteres.");
                DomainException.When(!AgenciaRegex().IsMatch(agenciaTratada), "A agência deve conter apenas números.");
            }

            if (numeroContaTratado is not null)
            {
                DomainException.When(numeroContaTratado.Length > NumeroContaMaxLength, $"O número da conta deve ter no máximo {NumeroContaMaxLength} caracteres.");
                DomainException.When(!NumeroContaRegex().IsMatch(numeroContaTratado), "O número da conta deve conter apenas números e, opcionalmente, um hífen antes do dígito (ex.: 84213-7).");
            }
        }

        // Campo opcional vazio ou só com espaços vira null
        private static string? TratarOpcional(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return null;
            }

            return valor.Trim();
        }

        [GeneratedRegex("^[0-9]+$")]
        private static partial Regex AgenciaRegex();

        // Dígitos, e opcionalmente um hífen seguido do dígito verificador (número ou X)
        [GeneratedRegex("^[0-9]+(-[0-9Xx])?$")]
        private static partial Regex NumeroContaRegex();
    }
}
