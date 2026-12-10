using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalismaSalonu.DataAccess;

public class CalismaSalonuContext : DbContext
{
    private static readonly DateTime SeedTarihi = new(2026, 12, 1);

    public CalismaSalonuContext() { }

    public CalismaSalonuContext(DbContextOptions<CalismaSalonuContext> options) : base(options) { }

    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Uye> Uyeler => Set<Uye>();
    public DbSet<Salon> Salonlar => Set<Salon>();
    public DbSet<Masa> Masalar => Set<Masa>();
    public DbSet<AbonelikPaketi> AbonelikPaketleri => Set<AbonelikPaketi>();
    public DbSet<UyeAbonelik> UyeAbonelikleri => Set<UyeAbonelik>();
    public DbSet<Oturum> Oturumlar => Set<Oturum>();
    public DbSet<Rezervasyon> Rezervasyonlar => Set<Rezervasyon>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(BaglantiAyarlari.BaglantiDizesi);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder c)
    {
        c.Properties<decimal>().HavePrecision(18, 2);   // para alanları
        c.Properties<string>().HaveMaxLength(200);      // varsayılan metin uzunluğu
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // ---------- Tablolar ve kısıtlar ----------
        mb.Entity<Personel>(e =>
        {
            e.ToTable("Personeller");
            e.HasIndex(p => p.KullaniciAdi).IsUnique();
            e.Property(p => p.Ad).HasMaxLength(50);
            e.Property(p => p.Soyad).HasMaxLength(50);
            e.Property(p => p.Telefon).HasMaxLength(11);
        });

        mb.Entity<Uye>(e =>
        {
            e.ToTable("Uyeler");
            e.HasIndex(u => u.TcKimlikNo).IsUnique();
            e.Property(u => u.TcKimlikNo).HasMaxLength(11);
            e.Property(u => u.Ad).HasMaxLength(50);
            e.Property(u => u.Soyad).HasMaxLength(50);
            e.Property(u => u.Telefon).HasMaxLength(11);
            e.Property(u => u.Notlar).HasMaxLength(1000);
        });

        mb.Entity<Salon>(e =>
        {
            e.ToTable("Salonlar");
            e.Property(s => s.Ad).HasMaxLength(100);
            e.Property(s => s.Aciklama).HasMaxLength(1000);
        });

        mb.Entity<Masa>(e =>
        {
            e.ToTable("Masalar");
            e.Property(m => m.MasaNo).HasMaxLength(10);
            e.HasIndex(m => new { m.SalonId, m.MasaNo }).IsUnique(); // aynı salonda aynı numara olamaz
        });

        // Kalıtım: tüm paket türleri tek tabloda, "PaketTuru" sütunuyla ayrılır (TPH)
        mb.Entity<AbonelikPaketi>(e =>
        {
            e.ToTable("AbonelikPaketleri");
            e.HasDiscriminator<string>("PaketTuru")
             .HasValue<SaatlikPaket>("Saatlik")
             .HasValue<SureliPaket>("Sureli");
            e.Property(p => p.Aciklama).HasMaxLength(1000);
        });

        mb.Entity<UyeAbonelik>().ToTable("UyeAbonelikleri");
        mb.Entity<Oturum>().ToTable("Oturumlar");
        mb.Entity<Rezervasyon>(e =>
        {
            e.ToTable("Rezervasyonlar");
            e.Property(r => r.Not).HasMaxLength(500);
        });
        mb.Entity<Odeme>(e =>
        {
            e.ToTable("Odemeler");
            e.Property(o => o.Aciklama).HasMaxLength(500);
        });

        // Kayıtlar yumuşak silindiği için zincirleme silmeyi kapatıyoruz
        foreach (var fk in mb.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;

        BaslangicVerileriniEkle(mb);
    }

    /// <summary>Veritabanı ilk oluşturulduğunda eklenecek hazır veriler.</summary>
    private static void BaslangicVerileriniEkle(ModelBuilder mb)
    {
        // Varsayılan yönetici -> kullanıcı adı: admin, şifre: admin123
        mb.Entity<Personel>().HasData(new Personel
        {
            Id = 1,
            Ad = "Sistem",
            Soyad = "Yöneticisi",
            Telefon = "05000000000",
            KullaniciAdi = "admin",
            SifreHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", // SHA-256("admin123")
            Rol = PersonelRol.Yonetici,
            OlusturmaTarihi = SeedTarihi
        });

        mb.Entity<Salon>().HasData(
            new Salon
            {
                Id = 1,
                Ad = "Sessiz Salon",
                Tur = SalonTuru.Sessiz,
                Aciklama = "Konuşmanın yasak olduğu bireysel çalışma salonu",
                OlusturmaTarihi = SeedTarihi
            },
            new Salon
            {
                Id = 2,
                Ad = "Grup Çalışma Salonu",
                Tur = SalonTuru.GrupCalisma,
                Aciklama = "Grup halinde çalışmaya uygun salon",
                OlusturmaTarihi = SeedTarihi
            });

        // Sessiz Salon: 4 satır x 5 sütun = 20 masa (A-01..A-20)
        // Grup Salonu: 3 satır x 4 sütun = 12 masa (B-01..B-12)
        var masalar = new List<Masa>();
        int id = 1;
        MasaUret(masalar, ref id, salonId: 1, harf: "A", satirSayisi: 4, sutunSayisi: 5);
        MasaUret(masalar, ref id, salonId: 2, harf: "B", satirSayisi: 3, sutunSayisi: 4);
        mb.Entity<Masa>().HasData(masalar);

        mb.Entity<SaatlikPaket>().HasData(
            new SaatlikPaket
            {
                Id = 1,
                Ad = "Saatlik Kullanım",
                Fiyat = 40,
                Aciklama = "Başlanan her saat ücretlendirilir",
                OlusturmaTarihi = SeedTarihi
            });

        mb.Entity<SureliPaket>().HasData(
            new SureliPaket { Id = 2, Ad = "Günlük Paket", Fiyat = 150, GunSayisi = 1, OlusturmaTarihi = SeedTarihi },
            new SureliPaket { Id = 3, Ad = "Haftalık Paket", Fiyat = 750, GunSayisi = 7, OlusturmaTarihi = SeedTarihi },
            new SureliPaket { Id = 4, Ad = "Aylık Paket", Fiyat = 2500, GunSayisi = 30, OlusturmaTarihi = SeedTarihi });
    }

    private static void MasaUret(List<Masa> liste, ref int id, int salonId, string harf, int satirSayisi, int sutunSayisi)
    {
        int sira = 1;
        for (int satir = 0; satir < satirSayisi; satir++)
        {
            for (int sutun = 0; sutun < sutunSayisi; sutun++)
            {
                liste.Add(new Masa
                {
                    Id = id++,
                    MasaNo = $"{harf}-{sira++:00}",
                    SalonId = salonId,
                    Satir = satir,
                    Sutun = sutun,
                    PrizVar = sutun != sutunSayisi / 2,   // ortadaki sütunda priz yok
                    CamKenari = sutun == 0,               // ilk sütun cam kenarı
                    OlusturmaTarihi = SeedTarihi
                });
            }
        }
    }
}