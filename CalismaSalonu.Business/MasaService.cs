using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

public class MasaService : BaseService<Masa>
{
    private readonly MasaRepository _masaRepo;
    private readonly OturumRepository _oturumRepo = new();

    public MasaService() : this(new MasaRepository()) { }

    private MasaService(MasaRepository repo) : base(repo)
    {
        _masaRepo = repo;
    }

    public List<Masa> SalonMasalari(int salonId) => _masaRepo.GetirSalonMasalari(salonId);

    public List<Masa> TumMasalar(bool sadeceAktifler = true) => _masaRepo.GetirTumuSalonlariyla(sadeceAktifler);

    /// <summary>Kullanım dışı bırakılmış masayı tekrar kullanıma açar.</summary>
    public void KullanimaAc(int masaId)
    {
        AktifKullanici.YoneticiKontrol();
        var masa = Getir(masaId);
        masa.Aktif = true;
        Repository.Guncelle(masa);
    }

    public override void Ekle(Masa masa)
    {
        AktifKullanici.YoneticiKontrol();
        base.Ekle(masa);
    }

    public override void Guncelle(Masa masa)
    {
        AktifKullanici.YoneticiKontrol();
        base.Guncelle(masa);
    }

    protected override void Dogrula(Masa m, bool yeniKayit)
    {
        if (m.SalonId <= 0)
            throw new IsKuraliException("Masa için bir salon seçilmelidir.");
        if (_masaRepo.VarMi(x => x.SalonId == m.SalonId && x.MasaNo == m.MasaNo && x.Id != m.Id))
            throw new IsKuraliException($"Bu salonda {m.MasaNo} numaralı masa zaten var.");
        if (_masaRepo.VarMi(x => x.Aktif && x.SalonId == m.SalonId && x.X == m.X
                       && x.Y == m.Y && x.Id != m.Id))
            throw new IsKuraliException("Salon planında bu konumda başka bir masa var.");
    }

    protected override void SilmeKontrolu(int id)
    {
        AktifKullanici.YoneticiKontrol();
        if (_oturumRepo.GetirMasaninAktifOturumu(id) is not null)
            throw new IsKuraliException("Dolu bir masa silinemez.");
    }
}