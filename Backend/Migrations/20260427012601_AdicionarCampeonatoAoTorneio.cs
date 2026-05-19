using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FutebolApi.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarCampeonatoAoTorneio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nome",
                table: "Torneios");

            migrationBuilder.AddColumn<int>(
                name: "Campeonatos",
                table: "Torneios",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Campeonatos",
                table: "Torneios");

            migrationBuilder.AddColumn<string>(
                name: "Nome",
                table: "Torneios",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
