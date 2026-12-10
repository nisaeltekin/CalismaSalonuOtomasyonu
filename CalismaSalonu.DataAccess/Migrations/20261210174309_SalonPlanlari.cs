using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalismaSalonu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SalonPlanlari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Sutun",
                table: "Masalar",
                newName: "Y");

            migrationBuilder.RenameColumn(
                name: "Satir",
                table: "Masalar",
                newName: "X");

            migrationBuilder.AddColumn<int>(
                name: "PlanGenislik",
                table: "Salonlar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PlanYukseklik",
                table: "Salonlar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Boyut",
                table: "Masalar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Grup",
                table: "Masalar",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SandalyeYonu",
                table: "Masalar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PlanOgeleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalonId = table.Column<int>(type: "int", nullable: false),
                    Tur = table.Column<int>(type: "int", nullable: false),
                    X = table.Column<int>(type: "int", nullable: false),
                    Y = table.Column<int>(type: "int", nullable: false),
                    Genislik = table.Column<int>(type: "int", nullable: false),
                    Yukseklik = table.Column<int>(type: "int", nullable: false),
                    Metin = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanOgeleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanOgeleri_Salonlar_SalonId",
                        column: x => x.SalonId,
                        principalTable: "Salonlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Boyut", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, "A blok", 180, 91, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 107, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Boyut", "CamKenari", "Grup", "PrizVar", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", true, 180, 123, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 139, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 155, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Boyut", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, "A blok", 180, 171, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 187, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Boyut", "CamKenari", "Grup", "PrizVar", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", true, 180, 203, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 219, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 235, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Boyut", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, "A blok", 180, 251, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 267, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Boyut", "CamKenari", "Grup", "PrizVar", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", true, 180, 283, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 299, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 315, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Boyut", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, "A blok", 180, 331, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 347, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Boyut", "CamKenari", "Grup", "PrizVar", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", true, 180, 363, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 379, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Boyut", "CamKenari", "Grup", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", 180, 395, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Boyut", "Grup", "MasaNo", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, "A blok", "A-21", 1, 180, 411, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Boyut", "CamKenari", "Grup", "MasaNo", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", "A-22", 1, 180, 427, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Boyut", "CamKenari", "Grup", "MasaNo", "PrizVar", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", "A-23", true, 1, 180, 443, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Boyut", "CamKenari", "Grup", "MasaNo", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", "A-24", 1, 180, 459, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Boyut", "Grup", "MasaNo", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, "A blok", "A-25", 1, 180, 475, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Boyut", "CamKenari", "Grup", "MasaNo", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", "A-26", 1, 180, 491, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Boyut", "CamKenari", "Grup", "MasaNo", "PrizVar", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", "A-27", true, 1, 180, 507, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Boyut", "CamKenari", "Grup", "MasaNo", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", "A-28", 1, 180, 523, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Boyut", "Grup", "MasaNo", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, "A blok", "A-29", 1, 180, 539, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Boyut", "CamKenari", "Grup", "MasaNo", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, true, "A blok", "A-30", 1, 180, 555, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Boyut", "Grup", "MasaNo", "PrizVar", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, "B blok", "B-01", true, 1, 270, 595, 57 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Boyut", "Grup", "MasaNo", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[] { 14, "B blok", "B-02", 1, 270, 595, 73 });

            migrationBuilder.InsertData(
                table: "Masalar",
                columns: new[] { "Id", "Aktif", "Boyut", "CamKenari", "Grup", "MasaNo", "OlusturmaTarihi", "PrizVar", "SalonId", "SandalyeYonu", "X", "Y" },
                values: new object[,]
                {
                    { 33, true, 14, false, "B blok", "B-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 89 },
                    { 34, true, 14, false, "B blok", "B-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 105 },
                    { 35, true, 14, false, "B blok", "B-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 121 },
                    { 36, true, 14, false, "B blok", "B-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 137 },
                    { 37, true, 14, false, "B blok", "B-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 153 },
                    { 38, true, 14, false, "B blok", "B-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 169 },
                    { 39, true, 14, false, "B blok", "B-09", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 185 },
                    { 40, true, 14, false, "B blok", "B-10", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 201 },
                    { 41, true, 14, false, "B blok", "B-11", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 217 },
                    { 42, true, 14, false, "B blok", "B-12", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 233 },
                    { 43, true, 14, false, "B blok", "B-13", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 249 },
                    { 44, true, 14, false, "B blok", "B-14", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 265 },
                    { 45, true, 14, false, "B blok", "B-15", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 281 },
                    { 46, true, 14, false, "B blok", "B-16", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 297 },
                    { 47, true, 14, false, "B blok", "B-17", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 313 },
                    { 48, true, 14, false, "B blok", "B-18", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 329 },
                    { 49, true, 14, false, "B blok", "B-19", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 345 },
                    { 50, true, 14, false, "B blok", "B-20", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 595, 361 },
                    { 51, true, 14, true, "C blok", "C-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 91, 361 },
                    { 52, true, 14, true, "C blok", "C-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 107, 361 },
                    { 53, true, 14, true, "C blok", "C-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 123, 361 },
                    { 54, true, 14, true, "C blok", "C-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 139, 361 },
                    { 55, true, 14, true, "C blok", "C-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 155, 361 },
                    { 56, true, 14, true, "C blok", "C-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 171, 361 },
                    { 57, true, 14, true, "C blok", "C-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 187, 361 },
                    { 58, true, 14, true, "C blok", "C-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 203, 361 },
                    { 59, true, 14, true, "C blok", "C-09", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 219, 361 },
                    { 60, true, 14, true, "C blok", "C-10", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 235, 361 },
                    { 61, true, 14, true, "C blok", "C-11", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 251, 361 },
                    { 62, true, 14, true, "C blok", "C-12", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 267, 361 },
                    { 63, true, 14, true, "C blok", "C-13", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 283, 361 },
                    { 64, true, 14, true, "C blok", "C-14", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 299, 361 },
                    { 65, true, 14, true, "C blok", "C-15", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 315, 361 },
                    { 66, true, 14, true, "C blok", "C-16", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 331, 361 },
                    { 67, true, 14, true, "C blok", "C-17", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 347, 361 },
                    { 68, true, 14, true, "C blok", "C-18", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 363, 361 },
                    { 69, true, 14, true, "C blok", "C-19", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 379, 361 },
                    { 70, true, 14, true, "C blok", "C-20", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 395, 361 },
                    { 71, true, 14, true, "C blok", "C-21", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 411, 361 },
                    { 72, true, 14, true, "C blok", "C-22", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 427, 361 },
                    { 73, true, 14, true, "C blok", "C-23", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 443, 361 },
                    { 74, true, 14, true, "C blok", "C-24", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 459, 361 },
                    { 75, true, 14, true, "C blok", "C-25", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 475, 361 },
                    { 76, true, 14, true, "C blok", "C-26", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 491, 361 },
                    { 77, true, 14, true, "C blok", "C-27", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 507, 361 },
                    { 78, true, 14, true, "C blok", "C-28", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 523, 361 },
                    { 79, true, 14, true, "C blok", "C-29", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 539, 361 },
                    { 80, true, 14, true, "C blok", "C-30", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 555, 361 },
                    { 81, true, 14, false, "D blok", "D-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 107, 153 },
                    { 82, true, 14, false, "D blok", "D-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 123, 153 },
                    { 83, true, 14, false, "D blok", "D-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 139, 153 },
                    { 84, true, 14, false, "D blok", "D-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 155, 153 },
                    { 85, true, 14, false, "D blok", "D-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 171, 153 },
                    { 86, true, 14, false, "D blok", "D-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 187, 153 },
                    { 87, true, 14, false, "D blok", "D-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 203, 153 },
                    { 88, true, 14, false, "D blok", "D-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 219, 153 },
                    { 89, true, 14, false, "D blok", "D-09", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 235, 153 },
                    { 90, true, 14, false, "D blok", "D-10", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 251, 153 },
                    { 91, true, 14, false, "D blok", "D-11", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 267, 153 },
                    { 92, true, 14, false, "D blok", "D-12", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 283, 153 },
                    { 93, true, 14, false, "D blok", "D-13", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 299, 153 },
                    { 94, true, 14, false, "D blok", "D-14", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 315, 153 },
                    { 95, true, 14, false, "D blok", "D-15", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 331, 153 },
                    { 96, true, 14, false, "D blok", "D-16", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 347, 153 },
                    { 97, true, 14, false, "D blok", "D-17", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 363, 153 },
                    { 98, true, 14, false, "D blok", "D-18", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 379, 153 },
                    { 99, true, 14, false, "D blok", "D-19", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 395, 153 },
                    { 100, true, 14, false, "D blok", "D-20", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 411, 153 },
                    { 101, true, 14, false, "D blok", "D-21", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 427, 153 },
                    { 102, true, 14, false, "E blok", "E-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 107, 265 },
                    { 103, true, 14, false, "E blok", "E-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 123, 265 },
                    { 104, true, 14, false, "E blok", "E-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 139, 265 },
                    { 105, true, 14, false, "E blok", "E-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 155, 265 },
                    { 106, true, 14, false, "E blok", "E-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 171, 265 },
                    { 107, true, 14, false, "E blok", "E-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 187, 265 },
                    { 108, true, 14, false, "E blok", "E-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 203, 265 },
                    { 109, true, 14, false, "E blok", "E-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 219, 265 },
                    { 110, true, 14, false, "E blok", "E-09", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 235, 265 },
                    { 111, true, 14, false, "E blok", "E-10", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 251, 265 },
                    { 112, true, 14, false, "E blok", "E-11", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 267, 265 },
                    { 113, true, 14, false, "E blok", "E-12", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 283, 265 },
                    { 114, true, 14, false, "E blok", "E-13", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 299, 265 },
                    { 115, true, 14, false, "E blok", "E-14", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 315, 265 },
                    { 116, true, 14, false, "E blok", "E-15", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 331, 265 },
                    { 117, true, 14, false, "E blok", "E-16", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 347, 265 },
                    { 118, true, 14, false, "E blok", "E-17", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 363, 265 },
                    { 119, true, 14, false, "E blok", "E-18", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 379, 265 },
                    { 120, true, 14, false, "E blok", "E-19", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 395, 265 },
                    { 121, true, 14, false, "E blok", "E-20", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 411, 265 },
                    { 122, true, 14, false, "E blok", "E-21", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 180, 427, 265 },
                    { 123, true, 14, false, "F blok", "F-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 451, 153 },
                    { 124, true, 14, false, "F blok", "F-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 451, 169 },
                    { 125, true, 14, false, "F blok", "F-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 451, 185 },
                    { 126, true, 14, false, "F blok", "F-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 451, 201 },
                    { 127, true, 14, false, "F blok", "F-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 451, 217 },
                    { 128, true, 14, false, "F blok", "F-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 451, 233 },
                    { 129, true, 14, false, "F blok", "F-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 451, 249 },
                    { 130, true, 14, false, "F blok", "F-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 451, 265 },
                    { 131, true, 14, false, "G blok", "G-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 515, 137 },
                    { 132, true, 14, false, "G blok", "G-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 515, 153 },
                    { 133, true, 14, false, "G blok", "G-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 515, 169 },
                    { 134, true, 14, false, "G blok", "G-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 515, 185 },
                    { 135, true, 14, false, "G blok", "G-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 515, 201 },
                    { 136, true, 14, false, "G blok", "G-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 515, 217 },
                    { 137, true, 14, false, "G blok", "G-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 515, 233 },
                    { 138, true, 14, false, "G blok", "G-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 515, 249 },
                    { 139, true, 14, false, "G blok", "G-09", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 515, 265 },
                    { 140, true, 14, false, "G blok", "G-10", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 270, 515, 281 },
                    { 141, true, 14, false, "H blok", "H-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 531, 137 },
                    { 142, true, 14, false, "H blok", "H-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 531, 153 },
                    { 143, true, 14, false, "H blok", "H-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 531, 169 },
                    { 144, true, 14, false, "H blok", "H-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 531, 185 },
                    { 145, true, 14, false, "H blok", "H-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 531, 201 },
                    { 146, true, 14, false, "H blok", "H-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 531, 217 },
                    { 147, true, 14, false, "H blok", "H-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 531, 233 },
                    { 148, true, 14, false, "H blok", "H-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 531, 249 },
                    { 149, true, 14, false, "H blok", "H-09", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 531, 265 },
                    { 150, true, 14, false, "H blok", "H-10", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 90, 531, 281 },
                    { 151, true, 18, false, "Uzun masa 1", "U1-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 129, 69 },
                    { 152, true, 18, false, "Uzun masa 1", "U1-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 129, 89 },
                    { 153, true, 18, false, "Uzun masa 1", "U1-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 149, 69 },
                    { 154, true, 18, false, "Uzun masa 1", "U1-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 149, 89 },
                    { 155, true, 18, false, "Uzun masa 1", "U1-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 169, 69 },
                    { 156, true, 18, false, "Uzun masa 1", "U1-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 169, 89 },
                    { 157, true, 18, false, "Uzun masa 1", "U1-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 189, 69 },
                    { 158, true, 18, false, "Uzun masa 1", "U1-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 189, 89 },
                    { 159, true, 18, false, "Uzun masa 2", "U2-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 129, 165 },
                    { 160, true, 18, false, "Uzun masa 2", "U2-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 129, 185 },
                    { 161, true, 18, false, "Uzun masa 2", "U2-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 149, 165 },
                    { 162, true, 18, false, "Uzun masa 2", "U2-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 149, 185 },
                    { 163, true, 18, false, "Uzun masa 2", "U2-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 169, 165 },
                    { 164, true, 18, false, "Uzun masa 2", "U2-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 169, 185 },
                    { 165, true, 18, false, "Uzun masa 2", "U2-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 189, 165 },
                    { 166, true, 18, false, "Uzun masa 2", "U2-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 189, 185 },
                    { 167, true, 18, false, "Uzun masa 3", "U3-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 129, 261 },
                    { 168, true, 18, false, "Uzun masa 3", "U3-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 129, 281 },
                    { 169, true, 18, false, "Uzun masa 3", "U3-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 149, 261 },
                    { 170, true, 18, false, "Uzun masa 3", "U3-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 149, 281 },
                    { 171, true, 18, false, "Uzun masa 3", "U3-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 169, 261 },
                    { 172, true, 18, false, "Uzun masa 3", "U3-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 169, 281 },
                    { 173, true, 18, false, "Uzun masa 3", "U3-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 189, 261 },
                    { 174, true, 18, false, "Uzun masa 3", "U3-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 189, 281 },
                    { 175, true, 18, false, "Uzun masa 4", "U4-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 129, 357 },
                    { 176, true, 18, false, "Uzun masa 4", "U4-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 129, 377 },
                    { 177, true, 18, false, "Uzun masa 4", "U4-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 149, 357 },
                    { 178, true, 18, false, "Uzun masa 4", "U4-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 149, 377 },
                    { 179, true, 18, false, "Uzun masa 4", "U4-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 169, 357 },
                    { 180, true, 18, false, "Uzun masa 4", "U4-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 169, 377 },
                    { 181, true, 18, false, "Uzun masa 4", "U4-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 189, 357 },
                    { 182, true, 18, false, "Uzun masa 4", "U4-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 189, 377 },
                    { 183, true, 18, false, "Uzun masa 5", "U5-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 129, 453 },
                    { 184, true, 18, false, "Uzun masa 5", "U5-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 129, 473 },
                    { 185, true, 18, false, "Uzun masa 5", "U5-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 149, 453 },
                    { 186, true, 18, false, "Uzun masa 5", "U5-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 149, 473 },
                    { 187, true, 18, false, "Uzun masa 5", "U5-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 169, 453 },
                    { 188, true, 18, false, "Uzun masa 5", "U5-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 169, 473 },
                    { 189, true, 18, false, "Uzun masa 5", "U5-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 189, 453 },
                    { 190, true, 18, false, "Uzun masa 5", "U5-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 189, 473 },
                    { 191, true, 16, false, "Yuvarlak 1", "Y1-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 340, 100 },
                    { 192, true, 16, false, "Yuvarlak 1", "Y1-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 72, 359, 114 },
                    { 193, true, 16, false, "Yuvarlak 1", "Y1-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 144, 352, 136 },
                    { 194, true, 16, false, "Yuvarlak 1", "Y1-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 216, 328, 136 },
                    { 195, true, 16, false, "Yuvarlak 1", "Y1-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 288, 321, 114 },
                    { 196, true, 16, false, "Yuvarlak 2", "Y2-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 340, 260 },
                    { 197, true, 16, false, "Yuvarlak 2", "Y2-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 72, 359, 274 },
                    { 198, true, 16, false, "Yuvarlak 2", "Y2-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 144, 352, 296 },
                    { 199, true, 16, false, "Yuvarlak 2", "Y2-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 216, 328, 296 },
                    { 200, true, 16, false, "Yuvarlak 2", "Y2-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 288, 321, 274 },
                    { 201, true, 16, false, "Yuvarlak 3", "Y3-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 340, 420 },
                    { 202, true, 16, false, "Yuvarlak 3", "Y3-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 72, 359, 434 },
                    { 203, true, 16, false, "Yuvarlak 3", "Y3-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 144, 352, 456 },
                    { 204, true, 16, false, "Yuvarlak 3", "Y3-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 216, 328, 456 },
                    { 205, true, 16, false, "Yuvarlak 3", "Y3-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 288, 321, 434 },
                    { 206, true, 16, false, "Yuvarlak 4", "Y4-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 450, 100 },
                    { 207, true, 16, false, "Yuvarlak 4", "Y4-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 72, 469, 114 },
                    { 208, true, 16, false, "Yuvarlak 4", "Y4-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 144, 462, 136 },
                    { 209, true, 16, false, "Yuvarlak 4", "Y4-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 216, 438, 136 },
                    { 210, true, 16, false, "Yuvarlak 4", "Y4-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 288, 431, 114 },
                    { 211, true, 16, false, "Yuvarlak 5", "Y5-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 450, 260 },
                    { 212, true, 16, false, "Yuvarlak 5", "Y5-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 72, 469, 274 },
                    { 213, true, 16, false, "Yuvarlak 5", "Y5-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 144, 462, 296 },
                    { 214, true, 16, false, "Yuvarlak 5", "Y5-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 216, 438, 296 },
                    { 215, true, 16, false, "Yuvarlak 5", "Y5-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 288, 431, 274 },
                    { 216, true, 16, false, "Yuvarlak 6", "Y6-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 450, 420 },
                    { 217, true, 16, false, "Yuvarlak 6", "Y6-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 72, 469, 434 },
                    { 218, true, 16, false, "Yuvarlak 6", "Y6-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 144, 462, 456 },
                    { 219, true, 16, false, "Yuvarlak 6", "Y6-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 216, 438, 456 },
                    { 220, true, 16, false, "Yuvarlak 6", "Y6-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 288, 431, 434 },
                    { 221, true, 16, false, "Oda 1", "O1-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 616, 65 },
                    { 222, true, 16, false, "Oda 1", "O1-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 634, 65 },
                    { 223, true, 16, false, "Oda 1", "O1-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 625, 83 },
                    { 224, true, 16, false, "Oda 2", "O2-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 616, 127 },
                    { 225, true, 16, false, "Oda 2", "O2-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 634, 127 },
                    { 226, true, 16, false, "Oda 2", "O2-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 616, 145 },
                    { 227, true, 16, false, "Oda 2", "O2-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 634, 145 },
                    { 228, true, 16, false, "Oda 3", "O3-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 616, 189 },
                    { 229, true, 16, false, "Oda 3", "O3-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 634, 189 },
                    { 230, true, 16, false, "Oda 3", "O3-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 616, 207 },
                    { 231, true, 16, false, "Oda 3", "O3-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 634, 207 },
                    { 232, true, 16, false, "Oda 4", "O4-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 616, 251 },
                    { 233, true, 16, false, "Oda 4", "O4-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 634, 251 },
                    { 234, true, 16, false, "Oda 4", "O4-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 616, 269 },
                    { 235, true, 16, false, "Oda 4", "O4-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 634, 269 },
                    { 236, true, 16, false, "Oda 5", "O5-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 616, 313 },
                    { 237, true, 16, false, "Oda 5", "O5-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 634, 313 },
                    { 238, true, 16, false, "Oda 5", "O5-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 616, 331 },
                    { 239, true, 16, false, "Oda 5", "O5-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 634, 331 },
                    { 240, true, 16, false, "Oda 6", "O6-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 616, 375 },
                    { 241, true, 16, false, "Oda 6", "O6-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 634, 375 },
                    { 242, true, 16, false, "Oda 6", "O6-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 616, 393 },
                    { 243, true, 16, false, "Oda 6", "O6-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 634, 393 },
                    { 244, true, 16, false, "Oda 7", "O7-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 616, 437 },
                    { 245, true, 16, false, "Oda 7", "O7-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 634, 437 },
                    { 246, true, 16, false, "Oda 7", "O7-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 616, 455 },
                    { 247, true, 16, false, "Oda 7", "O7-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 634, 455 },
                    { 248, true, 16, false, "Oda 8", "O8-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 616, 499 },
                    { 249, true, 16, false, "Oda 8", "O8-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 634, 499 },
                    { 250, true, 16, false, "Oda 8", "O8-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 180, 625, 517 }
                });

            migrationBuilder.InsertData(
                table: "PlanOgeleri",
                columns: new[] { "Id", "Aktif", "Genislik", "Metin", "OlusturmaTarihi", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[,]
                {
                    { 1, true, 532, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 80, 42, 334 },
                    { 2, true, 532, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, 80, 34, 4 },
                    { 3, true, 532, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, 80, 380, 4 },
                    { 4, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 612, 42, 334 },
                    { 5, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 76, 42, 88 },
                    { 6, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 76, 170, 72 },
                    { 7, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 76, 282, 94 },
                    { 8, true, 8, "Çıkış", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 74, 130, 40 },
                    { 9, true, 8, "Giriş", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 74, 242, 40 },
                    { 10, true, 0, "Pencere", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 346, 24, 0 },
                    { 11, true, 0, "Pencere", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 346, 396, 0 },
                    { 12, true, 0, "A blok · 30 masa", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 323, 96, 0 },
                    { 13, true, 0, "C blok · 30 masa", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 323, 336, 0 },
                    { 14, true, 0, "D blok · 21 masa", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 267, 132, 0 },
                    { 15, true, 0, "E blok · 21 masa", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 267, 298, 0 },
                    { 16, true, 0, "Koridor", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 267, 209, 0 },
                    { 17, true, 0, "F · 8", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 451, 298, 0 },
                    { 18, true, 0, "G · H", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 524, 306, 0 },
                    { 19, true, 0, "B · 20", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 6, 563, 112, 0 },
                    { 20, true, 580, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, 80, 40, 500 },
                    { 21, true, 432, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 3, 80, 32, 4 },
                    { 22, true, 432, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 3, 80, 544, 4 },
                    { 23, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 76, 40, 228 },
                    { 24, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 76, 312, 228 },
                    { 25, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 660, 40, 500 },
                    { 26, true, 8, "Giriş", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 74, 268, 44 },
                    { 27, true, 0, "Pencere", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 296, 22, 0 },
                    { 28, true, 0, "Pencere", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 296, 558, 0 },
                    { 29, true, 136, "Oda 1\n3 kişilik", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 5, 520, 44, 60 },
                    { 30, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 518, 66, 16 },
                    { 31, true, 136, "Oda 2\n4 kişilik", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 5, 520, 106, 60 },
                    { 32, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 518, 128, 16 },
                    { 33, true, 136, "Oda 3\n4 kişilik", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 5, 520, 168, 60 },
                    { 34, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 518, 190, 16 },
                    { 35, true, 136, "Oda 4\n4 kişilik", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 5, 520, 230, 60 },
                    { 36, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 518, 252, 16 },
                    { 37, true, 136, "Oda 5\n4 kişilik", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 5, 520, 292, 60 },
                    { 38, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 518, 314, 16 },
                    { 39, true, 136, "Oda 6\n4 kişilik", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 5, 520, 354, 60 },
                    { 40, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 518, 376, 16 },
                    { 41, true, 136, "Oda 7\n4 kişilik", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 5, 520, 416, 60 },
                    { 42, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 518, 438, 16 },
                    { 43, true, 136, "Oda 8\n3 kişilik", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 5, 520, 478, 60 },
                    { 44, true, 4, null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 518, 500, 16 },
                    { 45, true, 0, "Uzun masa 1", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 248, 80, 0 },
                    { 46, true, 0, "Uzun masa 2", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 248, 176, 0 },
                    { 47, true, 0, "Uzun masa 3", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 248, 272, 0 },
                    { 48, true, 0, "Uzun masa 4", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 248, 368, 0 },
                    { 49, true, 0, "Uzun masa 5", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 248, 464, 0 },
                    { 50, true, 0, "Yuvarlak 1", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 340, 174, 0 },
                    { 51, true, 0, "Yuvarlak 2", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 340, 334, 0 },
                    { 52, true, 0, "Yuvarlak 3", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 340, 494, 0 },
                    { 53, true, 0, "Yuvarlak 4", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 450, 174, 0 },
                    { 54, true, 0, "Yuvarlak 5", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 450, 334, 0 },
                    { 55, true, 0, "Yuvarlak 6", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 450, 494, 0 }
                });

            migrationBuilder.UpdateData(
                table: "Salonlar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Aciklama", "PlanGenislik", "PlanYukseklik" },
                values: new object[] { "150 kişilik bireysel çalışma salonu", 640, 410 });

            migrationBuilder.UpdateData(
                table: "Salonlar",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Aciklama", "PlanGenislik", "PlanYukseklik" },
                values: new object[] { "Odalar, uzun ve yuvarlak masalardan oluşan 100 kişilik salon", 700, 570 });

            migrationBuilder.CreateIndex(
                name: "IX_PlanOgeleri_SalonId",
                table: "PlanOgeleri",
                column: "SalonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlanOgeleri");

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 250);

            migrationBuilder.DropColumn(
                name: "PlanGenislik",
                table: "Salonlar");

            migrationBuilder.DropColumn(
                name: "PlanYukseklik",
                table: "Salonlar");

            migrationBuilder.DropColumn(
                name: "Boyut",
                table: "Masalar");

            migrationBuilder.DropColumn(
                name: "Grup",
                table: "Masalar");

            migrationBuilder.DropColumn(
                name: "SandalyeYonu",
                table: "Masalar");

            migrationBuilder.RenameColumn(
                name: "Y",
                table: "Masalar",
                newName: "Sutun");

            migrationBuilder.RenameColumn(
                name: "X",
                table: "Masalar",
                newName: "Satir");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Satir", "Sutun" },
                values: new object[] { 0, 0 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 0, 1 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CamKenari", "PrizVar", "Satir", "Sutun" },
                values: new object[] { false, false, 0, 2 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 0, 3 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 0, 4 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Satir", "Sutun" },
                values: new object[] { 1, 0 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CamKenari", "PrizVar", "Satir", "Sutun" },
                values: new object[] { false, false, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 1, 3 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 1, 4 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Satir", "Sutun" },
                values: new object[] { 2, 0 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 2, 1 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CamKenari", "PrizVar", "Satir", "Sutun" },
                values: new object[] { false, false, 2, 2 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 2, 3 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 2, 4 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Satir", "Sutun" },
                values: new object[] { 3, 0 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 3, 1 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CamKenari", "PrizVar", "Satir", "Sutun" },
                values: new object[] { false, false, 3, 2 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 3, 3 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CamKenari", "Satir", "Sutun" },
                values: new object[] { false, 3, 4 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "MasaNo", "SalonId", "Satir", "Sutun" },
                values: new object[] { "B-01", 2, 0, 0 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CamKenari", "MasaNo", "SalonId", "Satir", "Sutun" },
                values: new object[] { false, "B-02", 2, 0, 1 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CamKenari", "MasaNo", "PrizVar", "SalonId", "Satir", "Sutun" },
                values: new object[] { false, "B-03", false, 2, 0, 2 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CamKenari", "MasaNo", "SalonId", "Satir", "Sutun" },
                values: new object[] { false, "B-04", 2, 0, 3 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "MasaNo", "SalonId", "Satir", "Sutun" },
                values: new object[] { "B-05", 2, 1, 0 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CamKenari", "MasaNo", "SalonId", "Satir", "Sutun" },
                values: new object[] { false, "B-06", 2, 1, 1 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CamKenari", "MasaNo", "PrizVar", "SalonId", "Satir", "Sutun" },
                values: new object[] { false, "B-07", false, 2, 1, 2 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CamKenari", "MasaNo", "SalonId", "Satir", "Sutun" },
                values: new object[] { false, "B-08", 2, 1, 3 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "MasaNo", "SalonId", "Satir", "Sutun" },
                values: new object[] { "B-09", 2, 2, 0 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CamKenari", "MasaNo", "SalonId", "Satir", "Sutun" },
                values: new object[] { false, "B-10", 2, 2, 1 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "MasaNo", "PrizVar", "SalonId", "Satir", "Sutun" },
                values: new object[] { "B-11", false, 2, 2, 2 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "MasaNo", "SalonId", "Satir", "Sutun" },
                values: new object[] { "B-12", 2, 2, 3 });

            migrationBuilder.UpdateData(
                table: "Salonlar",
                keyColumn: "Id",
                keyValue: 1,
                column: "Aciklama",
                value: "Konuşmanın yasak olduğu bireysel çalışma salonu");

            migrationBuilder.UpdateData(
                table: "Salonlar",
                keyColumn: "Id",
                keyValue: 2,
                column: "Aciklama",
                value: "Grup halinde çalışmaya uygun salon");
        }
    }
}
