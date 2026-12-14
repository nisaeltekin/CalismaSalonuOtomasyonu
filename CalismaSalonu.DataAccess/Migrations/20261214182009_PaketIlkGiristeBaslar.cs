using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CalismaSalonu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class PaketIlkGiristeBaslar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IlkGirisBekleniyor",
                table: "UyeAbonelikleri",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IlkGirisBekleniyor",
                table: "UyeAbonelikleri");
        }
    }
}
