using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalismaSalonu.DataAccess;

public class UyeAbonelikRepository : GenericRepository<UyeAbonelik>
{
    public List<UyeAbonelik> GetirUyeninAbonelikleri(int uyeId)
    {
        using var ctx = YeniContext();
        return ctx.UyeAbonelikleri.AsNoTracking()
            .Where(a => a.UyeId == uyeId && a.Aktif)
            .Include(a => a.Paket)
            .OrderByDescending(a => a.BaslangicTarihi)
            .ToList();
    }

    /// <summary>Dashboard uyarısı için: önümüzdeki X gün içinde bitecek abonelikler.</summary>
    public List<UyeAbonelik> GetirBitmekUzereOlanlar(int gunSayisi)
    {
        var simdi = DateTime.Now;
        var sinir = simdi.AddDays(gunSayisi);
        using var ctx = YeniContext();
        return ctx.UyeAbonelikleri.AsNoTracking()
            .Where(a => a.Aktif && !a.IlkGirisBekleniyor && a.BitisTarihi != null
                     && a.BitisTarihi >= simdi && a.BitisTarihi <= sinir)
            .Include(a => a.Uye)
            .Include(a => a.Paket)
            .OrderBy(a => a.BitisTarihi)
            .ToList();
    }
}