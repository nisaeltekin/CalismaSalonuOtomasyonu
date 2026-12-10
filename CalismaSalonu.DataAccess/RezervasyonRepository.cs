using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalismaSalonu.DataAccess;

public class RezervasyonRepository : GenericRepository<Rezervasyon>
{
    public List<Rezervasyon> GetirTarihAraliginda(DateTime baslangic, DateTime bitis)
    {
        using var ctx = YeniContext();
        return ctx.Rezervasyonlar.AsNoTracking()
            .Where(r => r.Aktif && r.BaslangicZamani < bitis && r.BitisZamani > baslangic)
            .Include(r => r.Uye)
            .Include(r => r.Masa).ThenInclude(m => m.Salon)
            .OrderBy(r => r.BaslangicZamani)
            .ToList();
    }

    /// <summary>Çakışma kontrolü için: bir masanın bekleyen rezervasyonları.</summary>
    public List<Rezervasyon> GetirMasaninBekleyenleri(int masaId)
    {
        using var ctx = YeniContext();
        return ctx.Rezervasyonlar.AsNoTracking()
            .Where(r => r.Aktif && r.MasaId == masaId && r.Durum == RezervasyonDurumu.Bekliyor)
            .ToList();
    }
}