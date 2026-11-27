using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyFinance.IA.Domain.Entidades;

namespace MyFinance.IA.Infra.Data.Configurations
{
    public class MetaConfiguration : IEntityTypeConfiguration<Meta>
    {
        public void Configure(EntityTypeBuilder<Meta> builder)
        {
            builder.ToTable("Metas");

            builder.HasKey(m => m.Id);

            // O Id é gerado no construtor da entidade, não pelo banco
            builder.Property(m => m.Id).ValueGeneratedNever();

            // Sem chave estrangeira por enquanto: a tabela de usuários ainda não existe
            builder.Property(m => m.UsuarioId)
                .IsRequired();

            builder.Property(m => m.Nome)
                .HasMaxLength(Meta.NomeMaxLength)
                .IsRequired();

            builder.Property(m => m.Descricao)
                .HasMaxLength(Meta.DescricaoMaxLength);

            builder.Property(m => m.ValorAlvo)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(m => m.ValorGuardado)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(m => m.Prazo)
                .IsRequired();

            builder.Property(m => m.NomeIcone)
                .HasMaxLength(Meta.NomeIconeMaxLength)
                .IsRequired();

            builder.Property(m => m.DataCriacao)
                .IsRequired();

            builder.Property(m => m.DataAtualizacao);

            // Calculados a partir dos valores: não são gravados para não ficarem inconsistentes
            builder.Ignore(m => m.PercentualProgresso);
            builder.Ignore(m => m.Atingida);
            builder.Ignore(m => m.ValorRestante);

            // Toda consulta de metas filtra pelo usuário
            builder.HasIndex(m => new { m.UsuarioId, m.Nome })
                .HasDatabaseName("IX_Metas_UsuarioId_Nome");
        }
    }
}
