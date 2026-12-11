using System.ComponentModel;
using CalismaSalonu.Business;
using CalismaSalonu.Entities;
using DevExpress.Utils;

namespace CalismaSalonu.UI;

public record PaketSatiri(
    [property: Browsable(false)] int Id,
    [property: DisplayName("Paket")] string Ad,
    [property: DisplayName("Tür")] string Tur,
    [property: DisplayName("Fiyat")] decimal Fiyat,
    [property: DisplayName("Süre")] string Sure,
    [property: DisplayName("Açıklama")] string? Aciklama);

public class PaketlerForm : ListeFormu<PaketSatiri>
{
    private readonly PaketService _paketService = new();

    public PaketlerForm() : base("Paketler", "Paket adı ile ara...") { }

    protected override List<PaketSatiri> SatirlariGetir() =>
        _paketService.Listele()
            .Select(p => new PaketSatiri(
                p.Id, p.Ad, p.TurAdi, p.Fiyat,
                p is SureliPaket s ? $"{s.GunSayisi} gün" : "Kullandıkça (saatlik ücret)",
                p.Aciklama))
            .ToList();

    protected override int SatirId(PaketSatiri satir) => satir.Id;
    protected override string SatirAdi(PaketSatiri satir) => satir.Ad;

    protected override bool YeniKayitAc()
    {
        using var form = new PaketDuzenleForm();
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override bool DuzenlemeAc(int id)
    {
        using var form = new PaketDuzenleForm(id);
        return form.ShowDialog(this) == DialogResult.OK;
    }

    protected override void KayitSil(int id) => _paketService.Sil(id);

    protected override void BicimleriAyarla() =>
        SutunBicimi(nameof(PaketSatiri.Fiyat), FormatType.Numeric, "c2");
}