using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Obvestila.Data.Migrations
{
    /// <inheritdoc />
    public partial class DodanaObvestila : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "obvestila",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UporabnikId = table.Column<int>(type: "integer", nullable: false),
                    Sporocilo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Ustvarjeno = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_obvestila", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_obvestila_UporabnikId_Ustvarjeno",
                table: "obvestila",
                columns: new[] { "UporabnikId", "Ustvarjeno" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "obvestila");
        }
    }
}
