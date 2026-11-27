using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyFinance.IA.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class CriarTabelaMetas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Metas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    ValorAlvo = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    ValorGuardado = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                    Prazo = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    NomeIcone = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataAtualizacao = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Metas", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Metas_UsuarioId_Nome",
                table: "Metas",
                columns: new[] { "UsuarioId", "Nome" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Metas");
        }
    }
}
