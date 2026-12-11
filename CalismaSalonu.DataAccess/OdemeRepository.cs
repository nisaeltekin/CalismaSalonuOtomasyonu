using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalismaSalonu.DataAccess;

public class OdemeRepository : GenericRepository<Odeme>
{
    public List<Odeme> GetirTarihAraliginda(DateTime baslangic, DateTime bitis)
    {
        using var ctx = YeniContext();
        return ctx.Odemeler.AsNoTracking()
            .Where(o => o.Aktif && o.OdemeTarihi >= baslangic && o.OdemeTarihi < bitis)
            .Include(o => o.Uye)
            .Include(o => o.Personel)
            .Include(o => o.UyeAbonelik).ThenInclude(a => a!.Paket)
            .OrderByDescending(o => o.OdemeTarihi)
            .ToList();
    }

    public decimal ToplamTutar(DateTime baslangic, DateTime bitis)
    {
        using var ctx = YeniContext();
        return ctx.Odemeler
            .Where(o => o.Aktif && o.OdemeTarihi >= baslangic && o.OdemeTarihi < bitis)
            .Sum(o => o.Tutar);
    }
}