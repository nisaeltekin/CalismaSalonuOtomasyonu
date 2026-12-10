using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalismaSalonu.DataAccess;

public class PersonelRepository : GenericRepository<Personel>
{
    public Personel? GetirKullaniciAdiyla(string kullaniciAdi)
    {
        var aranan = kullaniciAdi.Trim().ToLowerInvariant();
        using var ctx = YeniContext();
        return ctx.Personeller.AsNoTracking()
            .FirstOrDefault(p => p.KullaniciAdi == aranan && p.Aktif);
    }
}