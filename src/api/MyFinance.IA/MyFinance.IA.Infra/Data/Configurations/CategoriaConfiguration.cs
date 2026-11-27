using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyFinance.IA.Domain.Entidades;

namespace MyFinance.IA.Infra.Data.Configurations
{
    public class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.ToTable("Categorias");

            builder.HasKey(c => c.Id);

            // O Id é gerado no construtor da entidade, não pelo banco
            builder.Property(c => c.Id).ValueGeneratedNever();

            builder.Property(c => c.Nome)
                .HasMaxLength(Categoria.NomeMaxLength)
                .IsRequired();

            // Grava "Receita"/"Despesa" para o banco ficar legível
            builder.Property(c => c.Tipo)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            // #RRGGBB
            builder.Property(c => c.Cor)
                .HasMaxLength(7)
                .IsRequired();

            builder.Property(c => c.LimiteMensal)
                .HasPrecision(18, 2);

            // Mesmo limite validado na entidade
            builder.Property(c => c.Descricao)
                .HasMaxLength(100);

            // Sem HasDefaultValue: o EF omitiria o "false" no INSERT e o banco gravaria o padrão
            builder.Property(c => c.Ativo)
                .IsRequired();

            builder.Property(c => c.EhPadrao)
                .IsRequired();

            // No máximo uma categoria padrão por tipo (uma de despesa e uma de receita).
            // Quando existir UserId, o índice passa a ser (UserId, Tipo).
            builder.HasIndex(c => c.Tipo)
                .IsUnique()
                .HasFilter("\"EhPadrao\" = 1")
                .HasDatabaseName("IX_Categorias_Tipo_Padrao");
        }
    }
}
