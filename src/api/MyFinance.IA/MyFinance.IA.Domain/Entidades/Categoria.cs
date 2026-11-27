using System.Text.RegularExpressions;
using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Exceptions;

namespace MyFinance.IA.Domain.Entidades
{
    public partial class Categoria
    {
        public const int NomeMinLength = 2;
        public const int NomeMaxLength = 50;

        // Categorias padrão: uma de despesa e uma de receita, criadas pelo sistema
        public const string NomePadraoDespesa = "Despesas gerais";
        public const string NomePadraoReceita = "Receitas gerais";
        public const string CorPadraoDespesa = "#E53935";
        public const string CorPadraoReceita = "#43A047";

        public Guid Id { get; private set; }
        public string Nome { get; private set; } = string.Empty;
        public string? Descricao { get; private set; }
        public TipoCategoria Tipo { get; private set; }
        public string Cor { get; private set; } = string.Empty;
        public decimal? LimiteMensal { get; private set; }
        public bool Ativo { get; private set; }

        /// <summary>
        /// Indica uma categoria criada pelo sistema. Não pode ser inativada nem removida,
        /// não tem nome nem tipo alterados e não conta no limite de categorias do plano.
        /// </summary>
        public bool EhPadrao { get; private set; }

        // TODO: UserId futuramente
        // public Guid UserId { get; private set; }

        private Categoria() { }

        /// <summary>
        /// Cria uma categoria personalizada do usuário.
        /// </summary>
        public Categoria(string nome, TipoCategoria tipo, string cor, decimal? limiteMensal, string? descricao)
        {
            Validar(nome, tipo, cor, descricao);
            ValidarNomeReservado(nome);

            Id = Guid.NewGuid();
            Nome = nome.Trim();
            Descricao = descricao?.Trim();
            Tipo = tipo;
            Cor = cor.Trim().ToUpperInvariant();
            LimiteMensal = limiteMensal;
            Ativo = true;
            EhPadrao = false;
        }

        /// <summary>
        /// Cria a categoria padrão do tipo informado ("Despesas gerais" ou "Receitas gerais").
        /// </summary>
        public static Categoria CriarPadrao(TipoCategoria tipo)
        {
            DomainException.When(!Enum.IsDefined(tipo), "O tipo da categoria é inválido.");

            var categoria = new Categoria
            {
                Id = Guid.NewGuid(),
                Nome = ObterNomePadrao(tipo),
                Tipo = tipo,
                Cor = tipo == TipoCategoria.Despesa ? CorPadraoDespesa : CorPadraoReceita,
                Ativo = true,
                EhPadrao = true
            };

            return categoria;
        }

        public static string ObterNomePadrao(TipoCategoria tipo) => tipo == TipoCategoria.Despesa ? NomePadraoDespesa : NomePadraoReceita;

        public void Atualizar(string nome, TipoCategoria tipo, string cor, decimal? limiteMensal, string? descricao)
        {
            Validar(nome, tipo, cor, descricao);

            if (EhPadrao)
            {
                // Na categoria padrão só cor, descrição e limite mensal podem mudar
                DomainException.When(!string.Equals(nome.Trim(), Nome, StringComparison.OrdinalIgnoreCase),
                    "O nome de uma categoria padrão não pode ser alterado.");
                DomainException.When(tipo != Tipo, "O tipo de uma categoria padrão não pode ser alterado.");
            }
            else
            {
                ValidarNomeReservado(nome);
                Nome = nome.Trim();
                Tipo = tipo;
            }

            Descricao = descricao?.Trim();
            Cor = cor.Trim().ToUpperInvariant();
            LimiteMensal = limiteMensal;
        }

        public void Inativar()
        {
            DomainException.When(EhPadrao, "Categorias padrão não podem ser inativadas.");
            DomainException.When(!Ativo, "A categoria já está inativa.");

            Ativo = false;
        }

        public void Ativar()
        {
            DomainException.When(Ativo, "A categoria já está ativa.");

            Ativo = true;
        }

        /// <summary>
        /// Deve ser chamado antes de remover a categoria.
        /// </summary>
        public void ValidarRemocao()
        {
            DomainException.When(EhPadrao, "Categorias padrão não podem ser removidas.");
        }

        private static void Validar(string nome, TipoCategoria tipo, string cor, string? descricao)
        {
            DomainException.When(string.IsNullOrWhiteSpace(nome), "O nome da categoria é obrigatório.");

            var nomeTratado = nome.Trim();
            DomainException.When(nomeTratado.Length < NomeMinLength, $"O nome da categoria deve ter no mínimo {NomeMinLength} caracteres.");
            DomainException.When(nomeTratado.Length > NomeMaxLength, $"O nome da categoria deve ter no máximo {NomeMaxLength} caracteres.");

            DomainException.When(!Enum.IsDefined(tipo), "O tipo da categoria é inválido.");

            DomainException.When(string.IsNullOrWhiteSpace(cor), "A cor da categoria é obrigatória.");
            DomainException.When(!CorHexRegex().IsMatch(cor.Trim()), "A cor da categoria deve estar no formato hexadecimal (#RRGGBB).");

            DomainException.When(descricao?.Trim().Length > 100, "A descrição da categoria deve ter no máximo 100 caracteres.");
        }

        // Evita uma categoria personalizada com o mesmo nome de uma padrão
        private static void ValidarNomeReservado(string nome)
        {
            var nomeTratado = nome.Trim();

            DomainException.When(
                string.Equals(nomeTratado, NomePadraoDespesa, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(nomeTratado, NomePadraoReceita, StringComparison.OrdinalIgnoreCase),
                $"O nome \"{nomeTratado}\" é reservado para as categorias padrão.");
        }

        [GeneratedRegex("^#[0-9A-Fa-f]{6}$")]
        private static partial Regex CorHexRegex();
    }
}
