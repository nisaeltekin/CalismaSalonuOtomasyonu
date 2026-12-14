using System.ComponentModel;
using CalismaSalonu.Business;
using DevExpress.Utils.Svg;
using DevExpress.XtraGrid.Views.Grid;

namespace CalismaSalonu.UI;

public record MasaSatiri(
    [property: Browsable(false)] int Id,
    [property: Browsable(false)] bool Aktif,
    [property: DisplayName("Masa No")] int No,
    [property: DisplayName("Salon")] string Salon,
    [property: DisplayName("Konum")] string Konum,
    [property: DisplayName("Priz")] bool Priz,
    [property: DisplayName("Cam Kenarı")] bool CamKenari,
    [property: DisplayName("Durum")] string Durum);

/// <summary>
/// Masaların özelliklerini düzenleme ve kullanım dışı bırakma ekranı.
/// Masa konumları kat planına bağlı olduğu için buradan yeni masa eklenmez.
/// </summary>
public class MasalarForm : ListeFormu<MasaSatiri>
{
    private readonly MasaService _masaService = new();

    public MasalarForm() : base("Masalar", "Masa numarası, salon veya konum ile ara...")
    {
        GridView.RowStyle += GridView_RowStyle;
    }

    protected override bool YeniKayitDestekleniyor => false;
    protected override string SilButonMetni => "Kullanım dışı bırak";
    protected override SvgImage SilIkonu => Ikonlar.KullanimDisi;
    protected override bool SilinebilirMi(MasaSatiri satir) => satir.Aktif;

    protected override IEnumerable<SatirIslemi> EkSatirIslemleri() => new[]
    {
        new SatirIslemi("Kullanıma aç", Ikonlar.KullanimaAc,
                        satir => KullanimaAc((MasaSatiri)satir),
                        satir => !((MasaSatiri)satir).Aktif)
    };

    protected override List<MasaSatiri> SatirlariGetir() =>
        _masaService.TumMasalar(sadeceAktifler: false)
            .Select(m => new MasaSatiri(
                m.Id, m.Aktif,
                int.TryParse(m.MasaNo, out var no) ? no : m.Id,
                m.Salon.Ad, m.Grup, m.PrizVar, m.CamKenari,
                m.Aktif ? "Kullanımda" : "Kullanım dışı"))
            .ToList();

    protected override int SatirId(MasaSatiri satir) => satir.Id;
    protected override string SatirAdi(MasaSatiri satir) => $"Masa {satir.No}";

    protected override string SilmeSorusu(MasaSatiri satir) =>
        $"Masa {satir.No} kullanım dışı bırakılsın mı?\nSalon planında görünmeyecek ve oturum açılamayacak.";

    protected override bool DuzenlemeAc(int id)
    {
        using var form = new MasaDuzenleForm(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _masaService.Sil(id);

    private void KullanimaAc(MasaSatiri satir)
    {
        if (!Mesaj.Onay($"Masa {satir.No} tekrar kullanıma açılsın mı?")) return;
        if (Mesaj.Dene(() => _masaService.KullanimaAc(satir.Id)))
            Yenile();
    }

    private void GridView_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (GridView.GetRow(e.RowHandle) is MasaSatiri { Aktif: false })
        {
            e.Appearance.ForeColor = Color.Gray;
            e.Appearance.BackColor = Color.FromArgb(241, 239, 232);
            e.HighPriority = true;
        }
    }
}