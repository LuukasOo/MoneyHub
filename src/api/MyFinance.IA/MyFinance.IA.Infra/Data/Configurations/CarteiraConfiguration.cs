using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyFinance.IA.Domain.Entidades;

namespace MyFinance.IA.Infra.Data.Configurations
{
    public class CarteiraConfiguration : IEntityTypeConfiguration<Carteira>
    {
        public void Configure(EntityTypeBuilder<Carteira> builder)
        {
            builder.ToTable("Carteiras");

            builder.HasKey(c => c.Id);

            // O Id é gerado no construtor da entidade, não pelo banco
            builder.Property(c => c.Id).ValueGeneratedNever();

            // Sem chave estrangeira por enquanto: a tabela de usuários ainda não existe
            builder.Property(c => c.UsuarioId)
                .IsRequired();

            builder.Property(c => c.Nome)
                .HasMaxLength(Carteira.NomeMaxLength)
                .IsRequired();

            // Grava "Dinheiro"/"ContaCorrente" para o banco ficar legível
            builder.Property(c => c.Tipo)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            // Dados bancários: só preenchidos em conta corrente
            builder.Property(c => c.Instituicao)
                .HasMaxLength(Carteira.InstituicaoMaxLength);

            builder.Property(c => c.Agencia)
                .HasMaxLength(Carteira.AgenciaMaxLength);

            builder.Property(c => c.NumeroConta)
                .HasMaxLength(Carteira.NumeroContaMaxLength);

            builder.Property(c => c.Saldo)
                .HasPrecision(18, 2)
                .IsRequired();

            // Sem HasDefaultValue: o EF omitiria o "false" no INSERT e o banco gravaria o padrão
            builder.Property(c => c.Ativo)
                .IsRequired();

            builder.Property(c => c.DataCriacao)
                .IsRequired();

            builder.Property(c => c.DataAtualizacao);

            // Toda consulta filtra pelo usuário (e, nos cards, pelas ativas)
            builder.HasIndex(c => new { c.UsuarioId, c.Ativo })
                .HasDatabaseName("IX_Carteiras_UsuarioId_Ativo");
        }
    }
}
