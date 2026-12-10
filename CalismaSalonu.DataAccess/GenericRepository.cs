using System.Linq.Expressions;
using CalismaSalonu.Entities;
using Microsoft.EntityFrameworkCore;

namespace CalismaSalonu.DataAccess;

/// <summary>
/// IRepository'nin ortak uygulaması. Özel sorgu gereken tablolar bu sınıftan türetilir.
/// Her işlem kendi kısa ömürlü DbContext'ini açar (WinForms için güvenli yaklaşım).
/// </summary>
public class GenericRepository<T> : IRepository<T> where T : BaseEntity
{
    protected static CalismaSalonuContext YeniContext() => new();

    public virtual List<T> GetirTumu(bool sadeceAktifler = true)
    {
        using var ctx = YeniContext();
        IQueryable<T> sorgu = ctx.Set<T>().AsNoTracking();
        if (sadeceAktifler)
            sorgu = sorgu.Where(x => x.Aktif);
        return sorgu.OrderBy(x => x.Id).ToList();
    }

    public virtual T? GetirId(int id)
    {
        using var ctx = YeniContext();
        return ctx.Set<T>().AsNoTracking().FirstOrDefault(x => x.Id == id);
    }

    public virtual List<T> Bul(Expression<Func<T, bool>> kosul)
    {
        using var ctx = YeniContext();
        return ctx.Set<T>().AsNoTracking().Where(kosul).ToList();
    }

    public virtual bool VarMi(Expression<Func<T, bool>> kosul)
    {
        using var ctx = YeniContext();
        return ctx.Set<T>().Any(kosul);
    }

    /// <summary>
    /// Yeni kayıt ekler. İlişkiler navigation ile değil, Id alanlarıyla
    /// (ör. MasaId, UyeId) verilmelidir.
    /// </summary>
    public virtual void Ekle(T entity)
    {
        using var ctx = YeniContext();
        ctx.Entry(entity).State = EntityState.Added;
        ctx.SaveChanges();
    }

    /// <summary>
    /// Kaydın sadece kendi alanlarını günceller. Bağlı nesneler (Uye, Masa vb.) etkilenmez.
    /// </summary>
    public virtual void Guncelle(T entity)
    {
        using var ctx = YeniContext();
        var mevcut = ctx.Set<T>().Find(entity.Id)
            ?? throw new KeyNotFoundException($"Güncellenecek kayıt bulunamadı (Id: {entity.Id}).");
        ctx.Entry(mevcut).CurrentValues.SetValues(entity);
        ctx.SaveChanges();
    }

    /// <summary>Yumuşak silme: kayıt silinmez, Aktif = false yapılır.</summary>
    public virtual void Sil(int id)
    {
        using var ctx = YeniContext();
        var mevcut = ctx.Set<T>().Find(id)
            ?? throw new KeyNotFoundException($"Silinecek kayıt bulunamadı (Id: {id}).");
        mevcut.Aktif = false;
        ctx.SaveChanges();
    }
}