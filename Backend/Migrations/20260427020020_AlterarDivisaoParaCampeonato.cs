using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FutebolApi.Migrations
{
    /// <inheritdoc />
    public partial class AlterarDivisaoParaCampeonato : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Divisao",
                table: "Times",
                newName: "Campeonato");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Campeonato",
                table: "Times",
                newName: "Divisao");
        }
    }
}
