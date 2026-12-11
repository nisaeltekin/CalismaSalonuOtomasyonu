using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CalismaSalonu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class OturumPlanlananBitis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PlanlananBitis",
                table: "Oturumlar",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlanlananBitis",
                table: "Oturumlar");
        }
    }
}
