using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyFinance.IA.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarCategoriaPadrao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EhPadrao",
                table: "Categorias",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_Tipo_Padrao",
                table: "Categorias",
                column: "Tipo",
                unique: true,
                filter: "\"EhPadrao\" = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Categorias_Tipo_Padrao",
                table: "Categorias");

            migrationBuilder.DropColumn(
                name: "EhPadrao",
                table: "Categorias");
        }
    }
}
