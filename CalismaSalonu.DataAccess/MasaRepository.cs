using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalismaSalonu.DataAccess;

public class MasaRepository : GenericRepository<Masa>
{
    /// <summary>
    /// Salon planı için: bir salonun masalarını, varsa o anki oturum ve üyesiyle getirir.
    /// </summary>
    public List<Masa> GetirSalonMasalari(int salonId)
    {
        using var ctx = YeniContext();
        return ctx.Masalar.AsNoTracking()
            .Where(m => m.SalonId == salonId && m.Aktif)
            .Include(m => m.Salon)
            .Include(m => m.Oturumlar.Where(o => o.CikisZamani == null)).ThenInclude(o => o.Uye)
            .OrderBy(m => m.Id)
            .ToList();
    }

    public List<Masa> GetirTumuSalonlariyla(bool sadeceAktifler = true)
    {
        using var ctx = YeniContext();
        IQueryable<Masa> sorgu = ctx.Masalar.AsNoTracking().Include(m => m.Salon);
        if (sadeceAktifler)
            sorgu = sorgu.Where(m => m.Aktif);
        return sorgu.OrderBy(m => m.Id).ToList();
    }
}