using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Biblioteka.Migrations
{
    /// <inheritdoc />
    public partial class skibidiInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Biblioteki",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Biblioteki", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BibliotekaKsiazki",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KsiazkaId = table.Column<int>(type: "int", nullable: false),
                    BibliotekaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BibliotekaKsiazki", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BibliotekaKsiazki_Biblioteki_BibliotekaId",
                        column: x => x.BibliotekaId,
                        principalTable: "Biblioteki",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BibliotekaKsiazki_Ksiazki_KsiazkaId",
                        column: x => x.KsiazkaId,
                        principalTable: "Ksiazki",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Biblioteki",
                columns: new[] { "Id", "Adres", "Nazwa" },
                values: new object[] { 1, "ul. Monopolowa 13 Warmara", "U Gracjana Ksiazka jak Śmietana" });

            migrationBuilder.CreateIndex(
                name: "IX_BibliotekaKsiazki_BibliotekaId",
                table: "BibliotekaKsiazki",
                column: "BibliotekaId");

            migrationBuilder.CreateIndex(
                name: "IX_BibliotekaKsiazki_KsiazkaId",
                table: "BibliotekaKsiazki",
                column: "KsiazkaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BibliotekaKsiazki");

            migrationBuilder.DropTable(
                name: "Biblioteki");
        }
    }
}
