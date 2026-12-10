using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalismaSalonu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class MasaNumaralariVePlanDuzeni : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "1" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "2" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "3" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "4" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "5" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "6" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "7" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "8" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "9" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "10" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "11" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "12" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "13" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "14" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "15" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "16" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "17" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "18" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "19" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "20" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "21" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "22" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "23" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "24" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "25" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "26" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "27" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "28" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "29" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Üst pencere sırası", "30" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "31" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "32" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "33" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "34" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "35" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "36" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "37" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "38" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "39" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "40" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "41" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "42" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "43" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "44" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "45" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "46" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "47" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "48" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "49" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Sağ duvar sırası", "50" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "51" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "52" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "53" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "54" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "55" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "56" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "57" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "58" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "59" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "60" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "61" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "62" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "63" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "64" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "65" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "66" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "67" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "68" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "69" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "70" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "71" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "72" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "73" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "74" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "75" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "76" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "77" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "78" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "79" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Alt pencere sırası", "80" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "81" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "82" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "83" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "84" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "85" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "86" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "87" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "88" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "89" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "90" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "91" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "92" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "93" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "94" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "95" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "96" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "97" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "98" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "99" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "100" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Çıkış sırası", "101" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "102" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "103" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "104" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "105" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "106" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "107" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "108" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "109" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "110" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "111" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "112" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "113" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "114" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "115" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "116" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "117" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "118" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "119" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "120" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "121" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Giriş sırası", "122" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta dikey sıra", "123" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta dikey sıra", "124" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta dikey sıra", "125" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta dikey sıra", "126" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta dikey sıra", "127" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta dikey sıra", "128" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta dikey sıra", "129" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta dikey sıra", "130" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sol)", "131" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sol)", "132" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sol)", "133" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sol)", "134" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sol)", "135" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sol)", "136" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sol)", "137" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sol)", "138" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sol)", "139" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sol)", "140" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sağ)", "141" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sağ)", "142" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sağ)", "143" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sağ)", "144" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sağ)", "145" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sağ)", "146" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sağ)", "147" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sağ)", "148" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sağ)", "149" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "Orta ada (sağ)", "150" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 151,
                column: "MasaNo",
                value: "151");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "152", 0, 149, 69 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "153", 169 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "154", 0, 189, 69 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "155", 180, 129, 89 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "156", 149 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "157", 180, 169, 89 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 158,
                column: "MasaNo",
                value: "158");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 159,
                column: "MasaNo",
                value: "159");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "160", 0, 149, 165 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "161", 169 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "162", 0, 189, 165 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 163,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "163", 180, 129, 185 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 164,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "164", 149 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 165,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "165", 180, 169, 185 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 166,
                column: "MasaNo",
                value: "166");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 167,
                column: "MasaNo",
                value: "167");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 168,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "168", 0, 149, 261 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 169,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "169", 169 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 170,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "170", 0, 189, 261 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 171,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "171", 180, 129, 281 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 172,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "172", 149 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "173", 180, 169, 281 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 174,
                column: "MasaNo",
                value: "174");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 175,
                column: "MasaNo",
                value: "175");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "176", 0, 149, 357 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "177", 169 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "178", 0, 189, 357 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "179", 180, 129, 377 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "180", 149 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "181", 180, 169, 377 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 182,
                column: "MasaNo",
                value: "182");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 183,
                column: "MasaNo",
                value: "183");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "184", 0, 149, 453 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "185", 169 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "186", 0, 189, 453 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "187", 180, 129, 473 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "188", 149 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "189", 180, 169, 473 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 190,
                column: "MasaNo",
                value: "190");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 191,
                column: "MasaNo",
                value: "191");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 192,
                column: "MasaNo",
                value: "192");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 193,
                column: "MasaNo",
                value: "193");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 194,
                column: "MasaNo",
                value: "194");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 195,
                column: "MasaNo",
                value: "195");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 196,
                column: "MasaNo",
                value: "196");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 197,
                column: "MasaNo",
                value: "197");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 198,
                column: "MasaNo",
                value: "198");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 199,
                column: "MasaNo",
                value: "199");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 200,
                column: "MasaNo",
                value: "200");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 201,
                column: "MasaNo",
                value: "201");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 202,
                column: "MasaNo",
                value: "202");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 203,
                column: "MasaNo",
                value: "203");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 204,
                column: "MasaNo",
                value: "204");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 205,
                column: "MasaNo",
                value: "205");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 206,
                column: "MasaNo",
                value: "206");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 207,
                column: "MasaNo",
                value: "207");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 208,
                column: "MasaNo",
                value: "208");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 209,
                column: "MasaNo",
                value: "209");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 210,
                column: "MasaNo",
                value: "210");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 211,
                column: "MasaNo",
                value: "211");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 212,
                column: "MasaNo",
                value: "212");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 213,
                column: "MasaNo",
                value: "213");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 214,
                column: "MasaNo",
                value: "214");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 215,
                column: "MasaNo",
                value: "215");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 216,
                column: "MasaNo",
                value: "216");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 217,
                column: "MasaNo",
                value: "217");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 218,
                column: "MasaNo",
                value: "218");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 219,
                column: "MasaNo",
                value: "219");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 220,
                column: "MasaNo",
                value: "220");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 221,
                column: "MasaNo",
                value: "221");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 222,
                column: "MasaNo",
                value: "222");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 223,
                column: "MasaNo",
                value: "223");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 224,
                column: "MasaNo",
                value: "224");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 225,
                column: "MasaNo",
                value: "225");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 226,
                column: "MasaNo",
                value: "226");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 227,
                column: "MasaNo",
                value: "227");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 228,
                column: "MasaNo",
                value: "228");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 229,
                column: "MasaNo",
                value: "229");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 230,
                column: "MasaNo",
                value: "230");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 231,
                column: "MasaNo",
                value: "231");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 232,
                column: "MasaNo",
                value: "232");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 233,
                column: "MasaNo",
                value: "233");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 234,
                column: "MasaNo",
                value: "234");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 235,
                column: "MasaNo",
                value: "235");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 236,
                column: "MasaNo",
                value: "236");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 237,
                column: "MasaNo",
                value: "237");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 238,
                column: "MasaNo",
                value: "238");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 239,
                column: "MasaNo",
                value: "239");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 240,
                column: "MasaNo",
                value: "240");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 241,
                column: "MasaNo",
                value: "241");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 242,
                column: "MasaNo",
                value: "242");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 243,
                column: "MasaNo",
                value: "243");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 244,
                column: "MasaNo",
                value: "244");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 245,
                column: "MasaNo",
                value: "245");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 246,
                column: "MasaNo",
                value: "246");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 247,
                column: "MasaNo",
                value: "247");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 248,
                column: "MasaNo",
                value: "248");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 249,
                column: "MasaNo",
                value: "249");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 250,
                column: "MasaNo",
                value: "250");

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Genislik", "X", "Y", "Yukseklik" },
                values: new object[] { 518, 84, 50, 318 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Genislik", "X", "Y" },
                values: new object[] { 518, 84, 46 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Genislik", "X", "Y" },
                values: new object[] { 518, 84, 368 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "X", "Y", "Yukseklik" },
                values: new object[] { 602, 46, 326 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "X", "Y", "Yukseklik" },
                values: new object[] { 80, 46, 87 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "X", "Y" },
                values: new object[] { 80, 173 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "X", "Y", "Yukseklik" },
                values: new object[] { 80, 285, 87 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "X", "Y" },
                values: new object[] { 78, 133 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "X", "Y" },
                values: new object[] { 78, 245 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "X", "Y" },
                values: new object[] { 343, 38 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "X", "Y" },
                values: new object[] { 343, 381 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Metin", "X", "Y" },
                values: new object[] { "Koridor", 267, 209 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 580, null, 2, 1, 80, 40, 500 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 432, null, 2, 3, 80, 32, 4 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 432, null, 2, 3, 80, 544, 4 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 2, 2, 76, 40, 228 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 2, 2, 76, 312, 228 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 2, 2, 660, 40, 500 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 8, "Giriş", 2, 4, 74, 268, 44 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Pencere", 6, 296, 24, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Pencere", 6, 296, 556, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 1\n3 kişilik", 5, 520, 44, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, 518, 66, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 2\n4 kişilik", 5, 520, 106, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, 518, 128, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 3\n4 kişilik", 5, 520, 168, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 190, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 4\n4 kişilik", 5, 520, 230, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 252, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 5\n4 kişilik", 5, 520, 292, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 314, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 6\n4 kişilik", 5, 520, 354, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 376, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 7\n4 kişilik", 5, 520, 416, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 438, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 8\n3 kişilik", 5, 520, 478, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 500, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Uzun masa 1", 6, 248, 80, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Uzun masa 2", 6, 248, 176, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Uzun masa 3", 6, 248, 272, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Uzun masa 4", 6, 248, 368, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Uzun masa 5", 6, 248, 464, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Yuvarlak 1", 6, 340, 174, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Yuvarlak 2", 6, 340, 334, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "Metin", "X", "Y" },
                values: new object[] { "Yuvarlak 3", 340, 494 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "Metin", "X", "Y" },
                values: new object[] { "Yuvarlak 4", 450, 174 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "Metin", "X", "Y" },
                values: new object[] { "Yuvarlak 5", 450, 334 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "Metin", "X", "Y" },
                values: new object[] { "Yuvarlak 6", 450, 494 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-01" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-02" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-03" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-04" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-05" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-06" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-07" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-08" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-09" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-10" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-11" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-12" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-13" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-14" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-15" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-16" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-17" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-18" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-19" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-20" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-21" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-22" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-23" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-24" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-25" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-26" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-27" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-28" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-29" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "A blok", "A-30" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-01" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-02" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-03" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-04" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-05" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-06" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-07" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-08" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-09" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-10" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-11" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-12" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-13" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-14" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-15" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-16" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-17" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-18" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-19" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "B blok", "B-20" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-01" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-02" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-03" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-04" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-05" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-06" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-07" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-08" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-09" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-10" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-11" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-12" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-13" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-14" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-15" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-16" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-17" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-18" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-19" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-20" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-21" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-22" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-23" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-24" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-25" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-26" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-27" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-28" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-29" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "C blok", "C-30" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-01" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-02" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-03" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-04" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-05" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-06" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-07" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-08" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-09" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-10" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-11" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-12" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-13" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-14" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-15" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-16" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-17" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-18" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-19" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-20" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "D blok", "D-21" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-01" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-02" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-03" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-04" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-05" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-06" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-07" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-08" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-09" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-10" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-11" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-12" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-13" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-14" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-15" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-16" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-17" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-18" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-19" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-20" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "E blok", "E-21" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "F blok", "F-01" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "F blok", "F-02" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "F blok", "F-03" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "F blok", "F-04" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "F blok", "F-05" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "F blok", "F-06" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "F blok", "F-07" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "F blok", "F-08" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "G blok", "G-01" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "G blok", "G-02" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "G blok", "G-03" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "G blok", "G-04" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "G blok", "G-05" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "G blok", "G-06" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "G blok", "G-07" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "G blok", "G-08" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "G blok", "G-09" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "G blok", "G-10" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "H blok", "H-01" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "H blok", "H-02" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "H blok", "H-03" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "H blok", "H-04" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "H blok", "H-05" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "H blok", "H-06" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "H blok", "H-07" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "H blok", "H-08" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "H blok", "H-09" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "Grup", "MasaNo" },
                values: new object[] { "H blok", "H-10" });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 151,
                column: "MasaNo",
                value: "U1-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U1-05", 180, 129, 89 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "U1-02", 149 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U1-06", 180, 149, 89 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U1-03", 0, 169, 69 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "U1-07", 169 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U1-04", 0, 189, 69 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 158,
                column: "MasaNo",
                value: "U1-08");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 159,
                column: "MasaNo",
                value: "U2-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U2-05", 180, 129, 185 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "U2-02", 149 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U2-06", 180, 149, 185 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 163,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U2-03", 0, 169, 165 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 164,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "U2-07", 169 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 165,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U2-04", 0, 189, 165 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 166,
                column: "MasaNo",
                value: "U2-08");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 167,
                column: "MasaNo",
                value: "U3-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 168,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U3-05", 180, 129, 281 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 169,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "U3-02", 149 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 170,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U3-06", 180, 149, 281 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 171,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U3-03", 0, 169, 261 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 172,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "U3-07", 169 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U3-04", 0, 189, 261 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 174,
                column: "MasaNo",
                value: "U3-08");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 175,
                column: "MasaNo",
                value: "U4-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U4-05", 180, 129, 377 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "U4-02", 149 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U4-06", 180, 149, 377 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U4-03", 0, 169, 357 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "U4-07", 169 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U4-04", 0, 189, 357 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 182,
                column: "MasaNo",
                value: "U4-08");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 183,
                column: "MasaNo",
                value: "U5-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U5-05", 180, 129, 473 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "U5-02", 149 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U5-06", 180, 149, 473 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U5-03", 0, 169, 453 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "MasaNo", "X" },
                values: new object[] { "U5-07", 169 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "MasaNo", "SandalyeYonu", "X", "Y" },
                values: new object[] { "U5-04", 0, 189, 453 });

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 190,
                column: "MasaNo",
                value: "U5-08");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 191,
                column: "MasaNo",
                value: "Y1-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 192,
                column: "MasaNo",
                value: "Y1-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 193,
                column: "MasaNo",
                value: "Y1-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 194,
                column: "MasaNo",
                value: "Y1-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 195,
                column: "MasaNo",
                value: "Y1-05");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 196,
                column: "MasaNo",
                value: "Y2-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 197,
                column: "MasaNo",
                value: "Y2-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 198,
                column: "MasaNo",
                value: "Y2-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 199,
                column: "MasaNo",
                value: "Y2-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 200,
                column: "MasaNo",
                value: "Y2-05");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 201,
                column: "MasaNo",
                value: "Y3-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 202,
                column: "MasaNo",
                value: "Y3-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 203,
                column: "MasaNo",
                value: "Y3-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 204,
                column: "MasaNo",
                value: "Y3-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 205,
                column: "MasaNo",
                value: "Y3-05");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 206,
                column: "MasaNo",
                value: "Y4-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 207,
                column: "MasaNo",
                value: "Y4-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 208,
                column: "MasaNo",
                value: "Y4-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 209,
                column: "MasaNo",
                value: "Y4-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 210,
                column: "MasaNo",
                value: "Y4-05");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 211,
                column: "MasaNo",
                value: "Y5-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 212,
                column: "MasaNo",
                value: "Y5-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 213,
                column: "MasaNo",
                value: "Y5-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 214,
                column: "MasaNo",
                value: "Y5-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 215,
                column: "MasaNo",
                value: "Y5-05");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 216,
                column: "MasaNo",
                value: "Y6-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 217,
                column: "MasaNo",
                value: "Y6-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 218,
                column: "MasaNo",
                value: "Y6-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 219,
                column: "MasaNo",
                value: "Y6-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 220,
                column: "MasaNo",
                value: "Y6-05");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 221,
                column: "MasaNo",
                value: "O1-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 222,
                column: "MasaNo",
                value: "O1-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 223,
                column: "MasaNo",
                value: "O1-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 224,
                column: "MasaNo",
                value: "O2-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 225,
                column: "MasaNo",
                value: "O2-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 226,
                column: "MasaNo",
                value: "O2-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 227,
                column: "MasaNo",
                value: "O2-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 228,
                column: "MasaNo",
                value: "O3-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 229,
                column: "MasaNo",
                value: "O3-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 230,
                column: "MasaNo",
                value: "O3-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 231,
                column: "MasaNo",
                value: "O3-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 232,
                column: "MasaNo",
                value: "O4-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 233,
                column: "MasaNo",
                value: "O4-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 234,
                column: "MasaNo",
                value: "O4-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 235,
                column: "MasaNo",
                value: "O4-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 236,
                column: "MasaNo",
                value: "O5-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 237,
                column: "MasaNo",
                value: "O5-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 238,
                column: "MasaNo",
                value: "O5-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 239,
                column: "MasaNo",
                value: "O5-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 240,
                column: "MasaNo",
                value: "O6-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 241,
                column: "MasaNo",
                value: "O6-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 242,
                column: "MasaNo",
                value: "O6-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 243,
                column: "MasaNo",
                value: "O6-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 244,
                column: "MasaNo",
                value: "O7-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 245,
                column: "MasaNo",
                value: "O7-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 246,
                column: "MasaNo",
                value: "O7-03");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 247,
                column: "MasaNo",
                value: "O7-04");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 248,
                column: "MasaNo",
                value: "O8-01");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 249,
                column: "MasaNo",
                value: "O8-02");

            migrationBuilder.UpdateData(
                table: "Masalar",
                keyColumn: "Id",
                keyValue: 250,
                column: "MasaNo",
                value: "O8-03");

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Genislik", "X", "Y", "Yukseklik" },
                values: new object[] { 532, 80, 42, 334 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Genislik", "X", "Y" },
                values: new object[] { 532, 80, 34 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Genislik", "X", "Y" },
                values: new object[] { 532, 80, 380 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "X", "Y", "Yukseklik" },
                values: new object[] { 612, 42, 334 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "X", "Y", "Yukseklik" },
                values: new object[] { 76, 42, 88 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "X", "Y" },
                values: new object[] { 76, 170 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "X", "Y", "Yukseklik" },
                values: new object[] { 76, 282, 94 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "X", "Y" },
                values: new object[] { 74, 130 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "X", "Y" },
                values: new object[] { 74, 242 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "X", "Y" },
                values: new object[] { 346, 24 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "X", "Y" },
                values: new object[] { 346, 396 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Metin", "X", "Y" },
                values: new object[] { "A blok · 30 masa", 323, 96 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "C blok · 30 masa", 1, 6, 323, 336, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "D blok · 21 masa", 1, 6, 267, 132, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "E blok · 21 masa", 1, 6, 267, 298, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Koridor", 1, 6, 267, 209, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "F · 8", 1, 6, 451, 298, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "G · H", 1, 6, 524, 306, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Genislik", "Metin", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "B · 20", 1, 6, 563, 112, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 580, null, 1, 80, 40, 500 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 432, null, 3, 80, 32, 4 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 432, null, 3, 80, 544, 4 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 2, 76, 40, 228 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 2, 76, 312, 228 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 2, 660, 40, 500 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 8, "Giriş", 4, 74, 268, 44 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Pencere", 6, 296, 22, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 0, "Pencere", 6, 296, 558, 0 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 1\n3 kişilik", 5, 520, 44, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 66, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 2\n4 kişilik", 5, 520, 106, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 128, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 3\n4 kişilik", 5, 520, 168, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 190, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 4\n4 kişilik", 5, 520, 230, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 252, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 5\n4 kişilik", 5, 520, 292, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 314, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 6\n4 kişilik", 5, 520, 354, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 376, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 7\n4 kişilik", 5, 520, 416, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 438, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 136, "Oda 8\n3 kişilik", 5, 520, 478, 60 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "Genislik", "Metin", "Tur", "X", "Y", "Yukseklik" },
                values: new object[] { 4, null, 4, 518, 500, 16 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "Metin", "X", "Y" },
                values: new object[] { "Uzun masa 1", 248, 80 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "Metin", "X", "Y" },
                values: new object[] { "Uzun masa 2", 248, 176 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "Metin", "X", "Y" },
                values: new object[] { "Uzun masa 3", 248, 272 });

            migrationBuilder.UpdateData(
                table: "PlanOgeleri",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "Metin", "X", "Y" },
                values: new object[] { "Uzun masa 4", 248, 368 });

            migrationBuilder.InsertData(
                table: "PlanOgeleri",
                columns: new[] { "Id", "Aktif", "Genislik", "Metin", "OlusturmaTarihi", "SalonId", "Tur", "X", "Y", "Yukseklik" },
                values: new object[,]
                {
                    { 49, true, 0, "Uzun masa 5", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 248, 464, 0 },
                    { 50, true, 0, "Yuvarlak 1", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 340, 174, 0 },
                    { 51, true, 0, "Yuvarlak 2", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 340, 334, 0 },
                    { 52, true, 0, "Yuvarlak 3", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 340, 494, 0 },
                    { 53, true, 0, "Yuvarlak 4", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 450, 174, 0 },
                    { 54, true, 0, "Yuvarlak 5", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 450, 334, 0 },
                    { 55, true, 0, "Yuvarlak 6", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 6, 450, 494, 0 }
                });
        }
    }
}
