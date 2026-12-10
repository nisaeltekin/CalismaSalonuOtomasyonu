using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalismaSalonu.DataAccess;

public class UyeRepository : GenericRepository<Uye>
{
    /// <summary>Ad, soyad, TC veya telefona göre arama.</summary>
    public List<Uye> Ara(string metin)
    {
        using var ctx = YeniContext();
        var sorgu = ctx.Uyeler.AsNoTracking().Where(u => u.Aktif);

        if (!string.IsNullOrWhiteSpace(metin))
        {
            var m = metin.Trim();
            sorgu = sorgu.Where(u => u.Ad.Contains(m) || u.Soyad.Contains(m)
                                  || u.TcKimlikNo.Contains(m) || u.Telefon.Contains(m));
        }
        return sorgu.OrderBy(u => u.Ad).ThenBy(u => u.Soyad).ToList();
    }

    /// <summary>Üyeleri abonelikleri ve paketleriyle birlikte getirir.</summary>
    public List<Uye> GetirTumuAboneliklerle()
    {
        using var ctx = YeniContext();
        return ctx.Uyeler.AsNoTracking()
            .Where(u => u.Aktif)
            .Include(u => u.Abonelikler.Where(a => a.Aktif)).ThenInclude(a => a.Paket)
            .OrderBy(u => u.Ad).ThenBy(u => u.Soyad)
            .ToList();
    }

    public Uye? GetirAboneliklerle(int id)
    {
        using var ctx = YeniContext();
        return ctx.Uyeler.AsNoTracking()
            .Include(u => u.Abonelikler.Where(a => a.Aktif)).ThenInclude(a => a.Paket)
            .FirstOrDefault(u => u.Id == id);
    }
}