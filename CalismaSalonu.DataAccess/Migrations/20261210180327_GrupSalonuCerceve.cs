using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CalismaSalonu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class GrupSalonuCerceve : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Y", "Yukseklik" },
                values: new object[] { 36, 508 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 14,
                column: "Y",
                value: 36);

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 15,
                column: "Y",
                value: 540);

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Y", "Yukseklik" },
                values: new object[] { 36, 232 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 17,
                column: "Yukseklik",
                value: 232);

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Y", "Yukseklik" },
                values: new object[] { 36, 508 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 19,
                column: "X",
                value: 76);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Y", "Yukseklik" },
                values: new object[] { 40, 500 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 14,
                column: "Y",
                value: 32);

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 15,
                column: "Y",
                value: 544);

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Y", "Yukseklik" },
                values: new object[] { 40, 228 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 17,
                column: "Yukseklik",
                value: 228);

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Y", "Yukseklik" },
                values: new object[] { 40, 500 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 19,
                column: "X",
                value: 74);
        }
    }
}
