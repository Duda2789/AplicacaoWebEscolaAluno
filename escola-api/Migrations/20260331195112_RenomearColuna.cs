using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EscolaApi.Migrations
{
    /// <inheritdoc />
    public partial class RenomearColuna : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SenhaHash",
                table: "Usuarios",
                newName: "Senha");

            migrationBuilder.RenameColumn(
                name: "CriadoEm",
                table: "Usuarios",
                newName: "DataCriacao");

            migrationBuilder.RenameColumn(
                name: "CriadoEm",
                table: "Alunos",
                newName: "DataCriacao");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Senha",
                table: "Usuarios",
                newName: "SenhaHash");

            migrationBuilder.RenameColumn(
                name: "DataCriacao",
                table: "Usuarios",
                newName: "CriadoEm");

            migrationBuilder.RenameColumn(
                name: "DataCriacao",
                table: "Alunos",
                newName: "CriadoEm");
        }
    }
}
