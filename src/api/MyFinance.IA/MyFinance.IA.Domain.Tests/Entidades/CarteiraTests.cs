using MyFinance.IA.Domain.Entidades;
using MyFinance.IA.Domain.Enums;
using MyFinance.IA.Domain.Exceptions;
using MyFinance.IA.Domain.Services.Carteiras;

namespace MyFinance.IA.Domain.Tests.Entidades
{
    public class CarteiraTests
    {
        private static readonly Guid UsuarioId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        private static Carteira CriarDinheiro(string nome, decimal saldo)
        {
            Carteira carteira = new Carteira(UsuarioId, nome, TipoCarteira.Dinheiro, null, null, null, saldo);
            return carteira;
        }

        private static Carteira CriarContaCorrente(string nome, string instituicao, string? agencia, string? numeroConta, decimal saldo)
        {
            Carteira carteira = new Carteira(UsuarioId, nome, TipoCarteira.ContaCorrente, instituicao, agencia, numeroConta, saldo);
            return carteira;
        }

        // ------------------------------------------------------------------
        // Criação por tipo
        // ------------------------------------------------------------------

        [Fact]
        public void Dinheiro_valido_so_com_nome_e_saldo()
        {
            Carteira carteira = CriarDinheiro("  Carteira  ", 350.50m);

            Assert.Equal("Carteira", carteira.Nome);
            Assert.Equal(TipoCarteira.Dinheiro, carteira.Tipo);
            Assert.Null(carteira.Instituicao);
            Assert.Null(carteira.Agencia);
            Assert.Null(carteira.NumeroConta);
            Assert.Equal(350.50m, carteira.Saldo);
            Assert.True(carteira.Ativo);
        }

        [Fact]
        public void Dinheiro_com_dados_bancarios_lanca_excecao()
        {
            DomainException excecao = Assert.Throws<DomainException>(() =>
                new Carteira(UsuarioId, "Carteira", TipoCarteira.Dinheiro, "Nu Pagamentos", null, null, 0m));

            Assert.Equal("Carteira de dinheiro não tem instituição, agência nem número de conta.", excecao.Message);
        }

        [Fact]
        public void Dinheiro_com_campos_bancarios_so_com_espacos_e_aceito()
        {
            Carteira carteira = new Carteira(UsuarioId, "Carteira", TipoCarteira.Dinheiro, " ", "", null, 0m);

            Assert.Null(carteira.Instituicao);
            Assert.Null(carteira.Agencia);
        }

        [Fact]
        public void Dinheiro_com_saldo_inicial_negativo_lanca_excecao()
        {
            DomainException excecao = Assert.Throws<DomainException>(() => CriarDinheiro("Carteira", -1m));

            Assert.Equal("O saldo inicial de uma carteira de dinheiro não pode ser negativo.", excecao.Message);
        }

        [Fact]
        public void Conta_corrente_valida_com_dados_bancarios()
        {
            Carteira carteira = CriarContaCorrente("Nubank", " Nu Pagamentos ", "0001", "84213-7", 8420.35m);

            Assert.Equal(TipoCarteira.ContaCorrente, carteira.Tipo);
            Assert.Equal("Nu Pagamentos", carteira.Instituicao);
            Assert.Equal("0001", carteira.Agencia);
            Assert.Equal("84213-7", carteira.NumeroConta);
        }

        [Fact]
        public void Conta_corrente_pode_comecar_negativa()
        {
            Carteira carteira = CriarContaCorrente("Itaú", "Itaú Unibanco", null, null, -150m);

            Assert.Equal(-150m, carteira.Saldo);
        }

        [Theory]
        [InlineData(" ", "Nu Pagamentos", null, null, "O nome da carteira é obrigatório.")]
        [InlineData("N", "Nu Pagamentos", null, null, "O nome da carteira deve ter no mínimo 2 caracteres.")]
        [InlineData("Nubank", " ", null, null, "A instituição é obrigatória para conta corrente.")]
        [InlineData("Nubank", "Nu Pagamentos", "00A1", null, "A agência deve conter apenas números.")]
        [InlineData("Nubank", "Nu Pagamentos", "0001", "84.213-7", "O número da conta deve conter apenas números e, opcionalmente, um hífen antes do dígito (ex.: 84213-7).")]
        public void Conta_corrente_com_dados_invalidos_lanca_excecao(string nome, string instituicao, string? agencia, string? numeroConta, string mensagemEsperada)
        {
            DomainException excecao = Assert.Throws<DomainException>(() =>
                CriarContaCorrente(nome, instituicao, agencia, numeroConta, 0m));

            Assert.Equal(mensagemEsperada, excecao.Message);
        }

        [Fact]
        public void Tipo_invalido_lanca_excecao()
        {
            DomainException excecao = Assert.Throws<DomainException>(() =>
                new Carteira(UsuarioId, "Carteira", (TipoCarteira)99, null, null, null, 0m));

            Assert.Equal("O tipo da carteira é inválido.", excecao.Message);
        }

        // ------------------------------------------------------------------
        // Atualização
        // ------------------------------------------------------------------

        [Fact]
        public void Atualizar_preserva_tipo_saldo_e_usuario()
        {
            Carteira carteira = CriarContaCorrente("Caixa", "Caixa", null, null, 15600m);

            carteira.Atualizar("Caixa Econômica", "Caixa Econômica Federal", "0632", "00012345-9");

            Assert.Equal("Caixa Econômica", carteira.Nome);
            Assert.Equal("0632", carteira.Agencia);
            Assert.Equal(TipoCarteira.ContaCorrente, carteira.Tipo);
            Assert.Equal(15600m, carteira.Saldo);
            Assert.Equal(UsuarioId, carteira.UsuarioId);
            Assert.NotNull(carteira.DataAtualizacao);
        }

        [Fact]
        public void Atualizar_dinheiro_com_dados_bancarios_lanca_excecao()
        {
            Carteira carteira = CriarDinheiro("Carteira", 10m);

            Assert.Throws<DomainException>(() => carteira.Atualizar("Carteira", "Nu Pagamentos", null, null));
        }

        // ------------------------------------------------------------------
        // Movimentação (transações)
        // ------------------------------------------------------------------

        [Fact]
        public void Conta_corrente_pode_ficar_negativa_no_debito()
        {
            Carteira carteira = CriarContaCorrente("Itaú", "Itaú Unibanco", null, null, 100m);

            carteira.Creditar(50m);
            carteira.Debitar(200m);

            Assert.Equal(-50m, carteira.Saldo);
        }

        [Fact]
        public void Dinheiro_pode_zerar_mas_nao_ficar_negativo()
        {
            Carteira carteira = CriarDinheiro("Carteira", 100m);

            carteira.Debitar(100m);
            Assert.Equal(0m, carteira.Saldo);

            DomainException excecao = Assert.Throws<DomainException>(() => carteira.Debitar(0.01m));
            Assert.Equal("Saldo em dinheiro insuficiente.", excecao.Message);
            Assert.Equal(0m, carteira.Saldo);
        }

        [Fact]
        public void Valor_zero_no_credito_ou_debito_lanca_excecao()
        {
            Carteira carteira = CriarDinheiro("Carteira", 100m);

            Assert.Throws<DomainException>(() => carteira.Creditar(0m));
            Assert.Throws<DomainException>(() => carteira.Debitar(0m));
        }

        [Fact]
        public void Carteira_inativa_nao_pode_ser_movimentada()
        {
            Carteira carteira = CriarDinheiro("Carteira", 100m);
            carteira.Inativar();

            DomainException excecao = Assert.Throws<DomainException>(() => carteira.Creditar(10m));

            Assert.Equal("Não é possível movimentar uma carteira inativa.", excecao.Message);
            Assert.Throws<DomainException>(() => carteira.Inativar());
        }

        // ------------------------------------------------------------------
        // Resumo e participação
        // ------------------------------------------------------------------

        /// <summary>
        /// Contas do print de contas bancárias: 12,2% · 4,2% · 22,5% · 61,1%, total 69.223,87.
        /// </summary>
        [Fact]
        public void Participacao_e_saldo_total_misturando_tipos()
        {
            Carteira nubank = CriarContaCorrente("Nubank", "Nu Pagamentos", "0001", "84213-7", 8420.35m);
            Carteira itau = CriarContaCorrente("Itaú", "Itaú Unibanco", "1529", "30987-2", 2903.40m);
            Carteira caixa = CriarContaCorrente("Caixa", "Caixa Econômica", "0632", "00012345-9", 15600m);
            Carteira dinheiro = CriarDinheiro("Carteira", 42300.12m);

            List<Carteira> carteiras = new List<Carteira>();
            carteiras.Add(nubank);
            carteiras.Add(itau);
            carteiras.Add(caixa);
            carteiras.Add(dinheiro);

            ResumoCarteiras resumo = ResumoCarteiras.Calcular(carteiras);

            Assert.Equal(69223.87m, resumo.SaldoTotal);
            Assert.Equal(4, resumo.QuantidadeCarteiras);
            Assert.Equal(12.16m, resumo.ParticipacaoDe(nubank));
            Assert.Equal(4.19m, resumo.ParticipacaoDe(itau));
            Assert.Equal(22.54m, resumo.ParticipacaoDe(caixa));
            Assert.Equal(61.11m, resumo.ParticipacaoDe(dinheiro));
        }

        [Fact]
        public void Saldo_negativo_entra_no_total_mas_nao_na_participacao()
        {
            Carteira positiva = CriarDinheiro("Carteira", 1000m);
            Carteira negativa = CriarContaCorrente("Itaú", "Itaú Unibanco", null, null, -200m);

            List<Carteira> carteiras = new List<Carteira>();
            carteiras.Add(positiva);
            carteiras.Add(negativa);

            ResumoCarteiras resumo = ResumoCarteiras.Calcular(carteiras);

            Assert.Equal(800m, resumo.SaldoTotal);
            Assert.Equal(100m, resumo.ParticipacaoDe(positiva));
            Assert.Equal(0m, resumo.ParticipacaoDe(negativa));
        }

        [Fact]
        public void Carteira_inativa_fica_fora_do_resumo()
        {
            Carteira ativa = CriarDinheiro("Carteira", 300m);
            Carteira inativa = CriarContaCorrente("Itaú", "Itaú Unibanco", null, null, 700m);
            inativa.Inativar();

            List<Carteira> carteiras = new List<Carteira>();
            carteiras.Add(ativa);
            carteiras.Add(inativa);

            ResumoCarteiras resumo = ResumoCarteiras.Calcular(carteiras);

            Assert.Equal(300m, resumo.SaldoTotal);
            Assert.Equal(1, resumo.QuantidadeCarteiras);
            Assert.Equal(0m, resumo.ParticipacaoDe(inativa));
        }
    }
}
