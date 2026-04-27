using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FutebolApi.Migrations
{
    /// <inheritdoc />
    public partial class RemoverTorneio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Times_Torneios_TorneioId",
                table: "Times");

            migrationBuilder.DropTable(
                name: "Torneios");

            migrationBuilder.DropIndex(
                name: "IX_Times_TorneioId",
                table: "Times");

            migrationBuilder.DropColumn(
                name: "TorneioId",
                table: "Times");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TorneioId",
                table: "Times",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Torneios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Campeonatos = table.Column<int>(type: "INTEGER", nullable: false),
                    Nacionalidade = table.Column<string>(type: "TEXT", nullable: false),
                    Premiacao = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Torneios", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Times_TorneioId",
                table: "Times",
                column: "TorneioId");

            migrationBuilder.AddForeignKey(
                name: "FK_Times_Torneios_TorneioId",
                table: "Times",
                column: "TorneioId",
                principalTable: "Torneios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
