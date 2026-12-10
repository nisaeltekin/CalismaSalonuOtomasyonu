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
            .OrderBy(m => m.Satir).ThenBy(m => m.Sutun)
            .ToList();
    }

    public List<Masa> GetirTumuSalonlariyla()
    {
        using var ctx = YeniContext();
        return ctx.Masalar.AsNoTracking()
            .Where(m => m.Aktif)
            .Include(m => m.Salon)
            .OrderBy(m => m.SalonId).ThenBy(m => m.MasaNo)
            .ToList();
    }
}