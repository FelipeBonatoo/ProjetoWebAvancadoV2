using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FutebolApi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveCamposSalario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Divisao",
                table: "Times");

            migrationBuilder.DropColumn(
                name: "SalarioMensal",
                table: "Jogadores");

            migrationBuilder.DropColumn(
                name: "ValorMercado",
                table: "Jogadores");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Divisao",
                table: "Times",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "SalarioMensal",
                table: "Jogadores",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorMercado",
                table: "Jogadores",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
