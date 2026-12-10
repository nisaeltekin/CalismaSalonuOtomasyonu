using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalismaSalonu.DataAccess;

public class OturumRepository : GenericRepository<Oturum>
{
    private static IQueryable<Oturum> Detayli(CalismaSalonuContext ctx) =>
        ctx.Oturumlar.AsNoTracking()
            .Include(o => o.Uye)
            .Include(o => o.Masa).ThenInclude(m => m.Salon)
            .Include(o => o.UyeAbonelik).ThenInclude(a => a!.Paket);

    /// <summary>Şu an devam eden (çıkış yapılmamış) oturumlar.</summary>
    public List<Oturum> GetirAktifOturumlar()
    {
        using var ctx = YeniContext();
        return Detayli(ctx)
            .Where(o => o.CikisZamani == null && o.Aktif)
            .OrderBy(o => o.GirisZamani)
            .ToList();
    }

    public Oturum? GetirDetayli(int id)
    {
        using var ctx = YeniContext();
        return Detayli(ctx).FirstOrDefault(o => o.Id == id);
    }

    public Oturum? GetirMasaninAktifOturumu(int masaId)
    {
        using var ctx = YeniContext();
        return Detayli(ctx).FirstOrDefault(o => o.MasaId == masaId && o.CikisZamani == null && o.Aktif);
    }

    public Oturum? GetirUyeninAktifOturumu(int uyeId)
    {
        using var ctx = YeniContext();
        return Detayli(ctx).FirstOrDefault(o => o.UyeId == uyeId && o.CikisZamani == null && o.Aktif);
    }

    /// <summary>Raporlar ve yapay zeka asistanı için: tarih aralığındaki oturumlar.</summary>
    public List<Oturum> GetirTarihAraliginda(DateTime baslangic, DateTime bitis)
    {
        using var ctx = YeniContext();
        return Detayli(ctx)
            .Where(o => o.Aktif && o.GirisZamani >= baslangic && o.GirisZamani < bitis)
            .OrderByDescending(o => o.GirisZamani)
            .ToList();
    }
}