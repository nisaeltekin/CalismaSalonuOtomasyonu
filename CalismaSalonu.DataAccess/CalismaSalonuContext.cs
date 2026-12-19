using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CalismaSalonu.DataAccess;

public class CalismaSalonuContext : DbContext
{
    private static readonly DateTime SeedTarihi = new(2026, 12, 1);

    public CalismaSalonuContext() { }

    /// <summary>
    /// Veritabanı yoksa oluşturur, eksik migration'ları uygular.
    /// Kurulum dosyasıyla yüklenen bir bilgisayarda ilk açılışta tablolar böylece hazırlanır.
    /// </summary>
    public static void VeritabaniniHazirla()
    {
        using var ctx = new CalismaSalonuContext();
        ctx.Database.Migrate();
    }

    public CalismaSalonuContext(DbContextOptions<CalismaSalonuContext> options) : base(options) { }

    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Uye> Uyeler => Set<Uye>();
    public DbSet<Salon> Salonlar => Set<Salon>();
    public DbSet<Masa> Masalar => Set<Masa>();
    public DbSet<PlanOgesi> PlanOgeleri => Set<PlanOgesi>();
    public DbSet<AbonelikPaketi> AbonelikPaketleri => Set<AbonelikPaketi>();
    public DbSet<UyeAbonelik> UyeAbonelikleri => Set<UyeAbonelik>();
    public DbSet<Oturum> Oturumlar => Set<Oturum>();
    public DbSet<Rezervasyon> Rezervasyonlar => Set<Rezervasyon>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(BaglantiAyarlari.BaglantiDizesi);

        // Model ile son migration arasındaki küçük farklar açılışı engellemesin
        optionsBuilder.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder c)
    {
        c.Properties<decimal>().HavePrecision(18, 2);   // para alanları
        c.Properties<string>().HaveMaxLength(200);      // varsayılan metin uzunluğu
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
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
            e.Property(m => m.Grup).HasMaxLength(50);
            e.HasIndex(m => new { m.SalonId, m.MasaNo }).IsUnique(); // aynı salonda aynı numara olamaz
        });

        mb.Entity<PlanOgesi>(e =>
        {
            e.ToTable("PlanOgeleri");
            e.Property(p => p.Metin).HasMaxLength(100);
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

        // İki salonun kat planı (250 masa + duvar, pencere, kapı, oda)
        mb.Entity<Salon>().HasData(SalonPlanVerisi.Salonlar());
        mb.Entity<Masa>().HasData(SalonPlanVerisi.Masalar());
        mb.Entity<PlanOgesi>().HasData(SalonPlanVerisi.PlanOgeleri());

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
}