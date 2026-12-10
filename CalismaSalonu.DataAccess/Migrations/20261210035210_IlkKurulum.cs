using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CalismaSalonu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AbonelikPaketleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PaketTuru = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    GunSayisi = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AbonelikPaketleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Personeller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SifreHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Rol = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personeller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Salonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tur = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salonlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Uyeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TcKimlikNo = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OkulBolum = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Uyeler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Masalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasaNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SalonId = table.Column<int>(type: "int", nullable: false),
                    Satir = table.Column<int>(type: "int", nullable: false),
                    Sutun = table.Column<int>(type: "int", nullable: false),
                    PrizVar = table.Column<bool>(type: "bit", nullable: false),
                    CamKenari = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Masalar_Salonlar_SalonId",
                        column: x => x.SalonId,
                        principalTable: "Salonlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UyeAbonelikleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UyeId = table.Column<int>(type: "int", nullable: false),
                    PaketId = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OdenenTutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UyeAbonelikleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UyeAbonelikleri_AbonelikPaketleri_PaketId",
                        column: x => x.PaketId,
                        principalTable: "AbonelikPaketleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UyeAbonelikleri_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rezervasyonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UyeId = table.Column<int>(type: "int", nullable: false),
                    MasaId = table.Column<int>(type: "int", nullable: false),
                    BaslangicZamani = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisZamani = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    Not = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rezervasyonlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rezervasyonlar_Masalar_MasaId",
                        column: x => x.MasaId,
                        principalTable: "Masalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rezervasyonlar_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Oturumlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UyeId = table.Column<int>(type: "int", nullable: false),
                    MasaId = table.Column<int>(type: "int", nullable: false),
                    UyeAbonelikId = table.Column<int>(type: "int", nullable: true),
                    GirisZamani = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CikisZamani = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ucret = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oturumlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Oturumlar_Masalar_MasaId",
                        column: x => x.MasaId,
                        principalTable: "Masalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Oturumlar_UyeAbonelikleri_UyeAbonelikId",
                        column: x => x.UyeAbonelikId,
                        principalTable: "UyeAbonelikleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Oturumlar_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Odemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UyeId = table.Column<int>(type: "int", nullable: false),
                    PersonelId = table.Column<int>(type: "int", nullable: true),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Yontem = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    UyeAbonelikId = table.Column<int>(type: "int", nullable: true),
                    OturumId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aktif = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odemeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Odemeler_Oturumlar_OturumId",
                        column: x => x.OturumId,
                        principalTable: "Oturumlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Odemeler_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Odemeler_UyeAbonelikleri_UyeAbonelikId",
                        column: x => x.UyeAbonelikId,
                        principalTable: "UyeAbonelikleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Odemeler_Uyeler_UyeId",
                        column: x => x.UyeId,
                        principalTable: "Uyeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AbonelikPaketleri",
                columns: new[] { "Id", "Aciklama", "Ad", "Aktif", "Fiyat", "OlusturmaTarihi", "PaketTuru" },
                values: new object[] { 1, "Başlanan her saat ücretlendirilir", "Saatlik Kullanım", true, 40m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Saatlik" });

            migrationBuilder.InsertData(
                table: "AbonelikPaketleri",
                columns: new[] { "Id", "Aciklama", "Ad", "Aktif", "Fiyat", "GunSayisi", "OlusturmaTarihi", "PaketTuru" },
                values: new object[,]
                {
                    { 2, null, "Günlük Paket", true, 150m, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sureli" },
                    { 3, null, "Haftalık Paket", true, 750m, 7, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sureli" },
                    { 4, null, "Aylık Paket", true, 2500m, 30, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sureli" }
                });

            migrationBuilder.InsertData(
                table: "Personeller",
                columns: new[] { "Id", "Ad", "Aktif", "Eposta", "KullaniciAdi", "OlusturmaTarihi", "Rol", "SifreHash", "Soyad", "Telefon" },
                values: new object[] { 1, "Sistem", true, null, "admin", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", "Yöneticisi", "05000000000" });

            migrationBuilder.InsertData(
                table: "Salonlar",
                columns: new[] { "Id", "Aciklama", "Ad", "Aktif", "OlusturmaTarihi", "Tur" },
                values: new object[,]
                {
                    { 1, "Konuşmanın yasak olduğu bireysel çalışma salonu", "Sessiz Salon", true, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, "Grup halinde çalışmaya uygun salon", "Grup Çalışma Salonu", true, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2 }
                });

            migrationBuilder.InsertData(
                table: "Masalar",
                columns: new[] { "Id", "Aktif", "CamKenari", "MasaNo", "OlusturmaTarihi", "PrizVar", "SalonId", "Satir", "Sutun" },
                values: new object[,]
                {
                    { 1, true, true, "A-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 0 },
                    { 2, true, false, "A-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 1 },
                    { 3, true, false, "A-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, 0, 2 },
                    { 4, true, false, "A-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 3 },
                    { 5, true, false, "A-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 0, 4 },
                    { 6, true, true, "A-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 1, 0 },
                    { 7, true, false, "A-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 1, 1 },
                    { 8, true, false, "A-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, 1, 2 },
                    { 9, true, false, "A-09", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 1, 3 },
                    { 10, true, false, "A-10", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 1, 4 },
                    { 11, true, true, "A-11", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 2, 0 },
                    { 12, true, false, "A-12", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 2, 1 },
                    { 13, true, false, "A-13", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, 2, 2 },
                    { 14, true, false, "A-14", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 2, 3 },
                    { 15, true, false, "A-15", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 2, 4 },
                    { 16, true, true, "A-16", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 3, 0 },
                    { 17, true, false, "A-17", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 3, 1 },
                    { 18, true, false, "A-18", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 1, 3, 2 },
                    { 19, true, false, "A-19", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 3, 3 },
                    { 20, true, false, "A-20", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 3, 4 },
                    { 21, true, true, "B-01", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 0 },
                    { 22, true, false, "B-02", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 1 },
                    { 23, true, false, "B-03", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, 0, 2 },
                    { 24, true, false, "B-04", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 0, 3 },
                    { 25, true, true, "B-05", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 1, 0 },
                    { 26, true, false, "B-06", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 1, 1 },
                    { 27, true, false, "B-07", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, 1, 2 },
                    { 28, true, false, "B-08", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 1, 3 },
                    { 29, true, true, "B-09", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 2, 0 },
                    { 30, true, false, "B-10", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 2, 1 },
                    { 31, true, false, "B-11", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), false, 2, 2, 2 },
                    { 32, true, false, "B-12", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 2, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Masalar_SalonId_MasaNo",
                table: "Masalar",
                columns: new[] { "SalonId", "MasaNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_OturumId",
                table: "Odemeler",
                column: "OturumId");

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_PersonelId",
                table: "Odemeler",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_UyeAbonelikId",
                table: "Odemeler",
                column: "UyeAbonelikId");

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_UyeId",
                table: "Odemeler",
                column: "UyeId");

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_MasaId",
                table: "Oturumlar",
                column: "MasaId");

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_UyeAbonelikId",
                table: "Oturumlar",
                column: "UyeAbonelikId");

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_UyeId",
                table: "Oturumlar",
                column: "UyeId");

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_KullaniciAdi",
                table: "Personeller",
                column: "KullaniciAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rezervasyonlar_MasaId",
                table: "Rezervasyonlar",
                column: "MasaId");

            migrationBuilder.CreateIndex(
                name: "IX_Rezervasyonlar_UyeId",
                table: "Rezervasyonlar",
                column: "UyeId");

            migrationBuilder.CreateIndex(
                name: "IX_UyeAbonelikleri_PaketId",
                table: "UyeAbonelikleri",
                column: "PaketId");

            migrationBuilder.CreateIndex(
                name: "IX_UyeAbonelikleri_UyeId",
                table: "UyeAbonelikleri",
                column: "UyeId");

            migrationBuilder.CreateIndex(
                name: "IX_Uyeler_TcKimlikNo",
                table: "Uyeler",
                column: "TcKimlikNo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Odemeler");

            migrationBuilder.DropTable(
                name: "Rezervasyonlar");

            migrationBuilder.DropTable(
                name: "Oturumlar");

            migrationBuilder.DropTable(
                name: "Personeller");

            migrationBuilder.DropTable(
                name: "Masalar");

            migrationBuilder.DropTable(
                name: "UyeAbonelikleri");

            migrationBuilder.DropTable(
                name: "Salonlar");

            migrationBuilder.DropTable(
                name: "AbonelikPaketleri");

            migrationBuilder.DropTable(
                name: "Uyeler");
        }
    }
}
