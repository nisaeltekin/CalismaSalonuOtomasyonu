using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

public class PaketService : BaseService<AbonelikPaketi>
{
    public PaketService() : base(new GenericRepository<AbonelikPaketi>()) { }

    public override void Ekle(AbonelikPaketi paket)
    {
        AktifKullanici.YoneticiKontrol();
        base.Ekle(paket);
    }

    public override void Guncelle(AbonelikPaketi paket)
    {
        AktifKullanici.YoneticiKontrol();
        base.Guncelle(paket);
    }

    protected override void Dogrula(AbonelikPaketi p, bool yeniKayit)
    {
        if (p.Fiyat <= 0)
            throw new IsKuraliException("Paket fiyatı sıfırdan büyük olmalıdır.");
        if (Repository.VarMi(x => x.Aktif && x.Ad == p.Ad && x.Id != p.Id))
            throw new IsKuraliException($"'{p.Ad}' adında bir paket zaten var.");
    }

    protected override void SilmeKontrolu(int id) => AktifKullanici.YoneticiKontrol();
}