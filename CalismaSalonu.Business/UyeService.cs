using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

public class UyeService : BaseService<Uye>
{
    private readonly UyeRepository _uyeRepo;
    private readonly UyeAbonelikRepository _abonelikRepo = new();
    private readonly OturumRepository _oturumRepo = new();
    private readonly OdemeRepository _odemeRepo = new();
    private readonly GenericRepository<AbonelikPaketi> _paketRepo = new();

    public UyeService() : this(new UyeRepository()) { }

    private UyeService(UyeRepository repo) : base(repo)
    {
        _uyeRepo = repo;
    }

    /// <summary>Son paket satışında üyenin masadaki oturumuyla ilgili yapılan değişiklik (ekranda gösterilir).</summary>
    public string? SonOturumNotu { get; private set; }

    public List<Uye> Ara(string metin) => _uyeRepo.Ara(metin);

    public List<Uye> ListeleAboneliklerle() => _uyeRepo.GetirTumuAboneliklerle();

    public List<UyeAbonelik> Abonelikleri(int uyeId) => _abonelikRepo.GetirUyeninAbonelikleri(uyeId);

    /// <summary>Üyenin şu an geçerli olan ya da ileri tarihte başlayacak paketleri.</summary>
    public List<UyeAbonelik> DevamEdenAbonelikler(int uyeId)
    {
        var simdi = DateTime.Now;
        return _abonelikRepo.GetirUyeninAbonelikleri(uyeId)
            .Where(a => a.GecerliMi(simdi) || a.BaslangicTarihi > simdi)
            .ToList();
    }

    /// <summary>
    /// Üyeye paket satar.
    /// mevcutPaketiDegistir = true ise devam eden paketler şu an sona erdirilir ve yeni paket hemen başlar.
    /// false ise süreli paket, mevcut süreli paketin bitişinden itibaren eklenir (uzatma).
    /// Ücretli paketlerde ödeme kaydı otomatik oluşturulur.
    /// </summary>
    public UyeAbonelik PaketSat(int uyeId, int paketId, OdemeYontemi yontem, bool mevcutPaketiDegistir = false)
    {
        var uye = Getir(uyeId);
        var paket = _paketRepo.GetirId(paketId) ?? throw new IsKuraliException("Paket bulunamadı.");
        var simdi = DateTime.Now;

        if (mevcutPaketiDegistir)
            MevcutPaketleriSonlandir(uyeId, simdi);

        var mevcutlar = _abonelikRepo.GetirUyeninAbonelikleri(uyeId);
        var baslangic = simdi;
        bool ilkGirisBekle = false;

        if (paket is SaatlikPaket)
        {
            if (mevcutlar.Any(a => a.BitisTarihi is null && a.GecerliMi(simdi)))
                throw new IsKuraliException($"{uye.AdSoyad} için zaten saatlik kullanım kaydı var.");
        }
        else
        {
            // Başlamış bir süreli paketi varsa yeni paket onun bitişinden itibaren kesintisiz eklenir (uzatma);
            // yoksa paketin süresi satış anında değil, üyenin ilk masaya oturduğu anda başlar.
            var sonSureli = mevcutlar
                .Where(a => !a.IlkGirisBekleniyor && a.BitisTarihi is not null && a.BitisTarihi > simdi)
                .OrderByDescending(a => a.BitisTarihi)
                .FirstOrDefault();
            if (sonSureli is not null)
                baslangic = sonSureli.BitisTarihi!.Value.AddTicks(1);
            else
                ilkGirisBekle = true;
        }

        var abonelik = new UyeAbonelik
        {
            UyeId = uyeId,
            PaketId = paketId,
            BaslangicTarihi = baslangic,
            BitisTarihi = paket.BitisTarihiHesapla(baslangic),   // polimorfik çağrı
            OdenenTutar = paket is SaatlikPaket ? 0 : paket.Fiyat,
            IlkGirisBekleniyor = ilkGirisBekle
        };
        _abonelikRepo.Ekle(abonelik);

        if (abonelik.OdenenTutar > 0)
        {
            _odemeRepo.Ekle(new Odeme
            {
                UyeId = uyeId,
                PersonelId = AktifKullanici.Personel?.Id,
                Tutar = abonelik.OdenenTutar,
                Yontem = yontem,
                UyeAbonelikId = abonelik.Id,
                Aciklama = $"{paket.Ad} satışı"
            });
        }

        // Üye o an salondaysa oturumu yeni paketle uyumlu hâle getirilir (paketsiz oturma kalmasın)
        SonOturumNotu = AktifOturumuGuncelle(uyeId, yontem);
        return abonelik;
    }

    /// <summary>
    /// Üye salondaysa oturumunu geçerli paketiyle uyumlu hâle getirir:
    /// aynı süreli paket uzadıysa masanın ayrıldığı süre uzatılır; paket değiştiyse eski oturum eski paketin
    /// kurallarıyla kapatılır (saatlikse o ana kadarki ücret alınır) ve üye aynı masada yeni paketiyle devam eder.
    /// </summary>
    private string? AktifOturumuGuncelle(int uyeId, OdemeYontemi yontem)
    {
        var oturum = _oturumRepo.GetirUyeninAktifOturumu(uyeId);
        if (oturum is null) return null;

        var simdi = DateTime.Now;
        var uye = _uyeRepo.GetirAboneliklerle(uyeId) ?? throw new IsKuraliException("Üye bulunamadı.");
        var gecerli = uye.GecerliAbonelik(simdi);
        var masaNo = oturum.Masa.MasaNo;

        // Aynı paketle devam: sadece süreli pakette masanın ayrıldığı süre güncellenir
        if (gecerli is not null && gecerli.Id == oturum.UyeAbonelikId)
        {
            if (gecerli.BitisTarihi is null) return null;
            var yeniBitis = uye.Abonelikler
                .Where(a => a.Aktif && !a.IlkGirisBekleniyor && a.BitisTarihi > simdi)
                .Max(a => a.BitisTarihi);
            if (yeniBitis == oturum.PlanlananBitis) return null;

            oturum.PlanlananBitis = yeniBitis;
            _oturumRepo.Guncelle(oturum);
            return $"Masa {masaNo} artık {yeniBitis:dd.MM.yyyy HH:mm}'e kadar bu üyeye ayrıldı.";
        }

        // Paket değişti: eski oturum kapatılır, aynı masada yeni paketle yeni oturum açılır
        var oturumService = new OturumService();
        int masaId = oturum.MasaId;
        var cikis = oturumService.CikisYap(oturum.Id, yontem);
        var not = cikis.Ucret > 0
            ? $"Önceki saatlik kullanımın ücreti ({cikis.Ucret:c2}) tahsil edildi.\n"
            : string.Empty;

        if (gecerli is null)
            return not + $"Üyenin geçerli paketi kalmadığı için masa {masaNo} boşaltıldı.";

        var yeni = oturumService.GirisYap(uyeId, masaId);
        return not + (yeni.PlanlananBitis is { } bitis
            ? $"Üye masa {masaNo}'da yeni paketiyle devam ediyor; masa {bitis:dd.MM.yyyy HH:mm}'e kadar ayrıldı."
            : $"Üye masa {masaNo}'da saatlik kullanımla devam ediyor.");
    }

    /// <summary>Devam eden paketleri şu an bitirir; henüz başlamamış olanları iptal eder.</summary>
    private void MevcutPaketleriSonlandir(int uyeId, DateTime simdi)
    {
        foreach (var abonelik in DevamEdenAbonelikler(uyeId))
        {
            if (abonelik.IlkGirisBekleniyor || abonelik.BaslangicTarihi > simdi)   // hiç kullanılmamış
            {
                _abonelikRepo.Sil(abonelik.Id);
            }
            else
            {
                abonelik.BitisTarihi = simdi;
                _abonelikRepo.Guncelle(abonelik);
            }
        }
    }

    protected override void Dogrula(Uye u, bool yeniKayit)
    {
        if (_uyeRepo.VarMi(x => x.TcKimlikNo == u.TcKimlikNo && x.Id != u.Id))
            throw new IsKuraliException("Bu TC kimlik numarasıyla kayıtlı bir üye zaten var.");
        if (u.DogumTarihi is not null && u.DogumTarihi > DateTime.Today)
            throw new IsKuraliException("Doğum tarihi bugünden ileri olamaz.");
    }

    protected override void SilmeKontrolu(int id)
    {
        if (_oturumRepo.GetirUyeninAktifOturumu(id) is not null)
            throw new IsKuraliException("Salonda oturan bir üye silinemez. Önce çıkış işlemi yapın.");
    }
}