using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

public class SalonService : BaseService<Salon>
{
    private readonly MasaRepository _masaRepo = new();
    private readonly GenericRepository<PlanOgesi> _planRepo = new();

    /// <summary>Salon planında çizilecek duvar, pencere, kapı, oda ve yazılar.</summary>
    public List<PlanOgesi> PlanOgeleri(int salonId) =>
        _planRepo.Bul(p => p.SalonId == salonId && p.Aktif);

    public SalonService() : base(new GenericRepository<Salon>()) { }

    /// <summary>Program açılırken veritabanını hazırlar (yoksa oluşturur).</summary>
    public static void VeritabaniniHazirla() => CalismaSalonuContext.VeritabaniniHazirla();

    public override void Ekle(Salon salon)
    {
        AktifKullanici.YoneticiKontrol();
        base.Ekle(salon);
    }

    public override void Guncelle(Salon salon)
    {
        AktifKullanici.YoneticiKontrol();
        base.Guncelle(salon);
    }

    protected override void Dogrula(Salon s, bool yeniKayit)
    {
        if (Repository.VarMi(x => x.Aktif && x.Ad == s.Ad && x.Id != s.Id))
            throw new IsKuraliException($"'{s.Ad}' adında bir salon zaten var.");
    }

    protected override void SilmeKontrolu(int id)
    {
        AktifKullanici.YoneticiKontrol();
        if (_masaRepo.VarMi(m => m.SalonId == id && m.Aktif))
            throw new IsKuraliException("Bu salonda kayıtlı masalar var. Önce masaları silin.");
    }
}