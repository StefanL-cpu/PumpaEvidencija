using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PumpaEvidencija.Migrations
{
    /// <inheritdoc />
    public partial class Pocetna : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Prevoznici",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prevoznici", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pumpe",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Naziv = table.Column<string>(type: "TEXT", nullable: false),
                    Grad = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pumpe", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rezervoari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PumpaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Oznaka = table.Column<string>(type: "TEXT", nullable: false),
                    Gorivo = table.Column<string>(type: "TEXT", nullable: false),
                    Kapacitet = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervoari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rezervoari_Pumpe_PumpaId",
                        column: x => x.PumpaId,
                        principalTable: "Pumpe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PrijemiGoriva",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RezervoarId = table.Column<int>(type: "INTEGER", nullable: false),
                    PrevoznikId = table.Column<int>(type: "INTEGER", nullable: false),
                    Datum = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BrojOtpremnice = table.Column<string>(type: "TEXT", nullable: false),
                    Vozac = table.Column<string>(type: "TEXT", nullable: false),
                    KolicinaOtpremnica = table.Column<int>(type: "INTEGER", nullable: false),
                    KolicinaIzmerena = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrijemiGoriva", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrijemiGoriva_Prevoznici_PrevoznikId",
                        column: x => x.PrevoznikId,
                        principalTable: "Prevoznici",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PrijemiGoriva_Rezervoari_RezervoarId",
                        column: x => x.RezervoarId,
                        principalTable: "Rezervoari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrijemiGoriva_PrevoznikId",
                table: "PrijemiGoriva",
                column: "PrevoznikId");

            migrationBuilder.CreateIndex(
                name: "IX_PrijemiGoriva_RezervoarId",
                table: "PrijemiGoriva",
                column: "RezervoarId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervoari_PumpaId",
                table: "Rezervoari",
                column: "PumpaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrijemiGoriva");

            migrationBuilder.DropTable(
                name: "Prevoznici");

            migrationBuilder.DropTable(
                name: "Rezervoari");

            migrationBuilder.DropTable(
                name: "Pumpe");
        }
    }
}
