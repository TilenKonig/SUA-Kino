using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Obvestila.Data.Migrations
{
    /// <inheritdoc />
    public partial class DodanoPrebrano : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Prebrano",
                table: "obvestila",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Prebrano",
                table: "obvestila");
        }
    }
}
