using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyFinance.IA.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarDescricaoEAtivoCategoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Ativo",
                table: "Categorias",
                type: "INTEGER",
                nullable: false,
                // Categorias já existentes continuam ativas
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "Descricao",
                table: "Categorias",
                type: "TEXT",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ativo",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "Descricao",
                table: "Categorias");
        }
    }
}
