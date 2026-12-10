using CalismaSalonu.DataAccess;
using CalismaSalonu.Entities;

namespace CalismaSalonu.Business;

/// <summary>
/// Tüm servislerin ortak atası. Ekle/Güncelle/Sil akışı burada sabittir;
/// her alt sınıf yalnızca kendi kurallarını Dogrula() içinde yazar.
/// </summary>
public abstract class BaseService<T> where T : BaseEntity
{
    protected readonly IRepository<T> Repository;

    protected BaseService(IRepository<T> repository)
    {
        Repository = repository;
    }

    public virtual List<T> Listele() => Repository.GetirTumu();

    public virtual T Getir(int id) =>
        Repository.GetirId(id) ?? throw new IsKuraliException("Kayıt bulunamadı.");

    public virtual void Ekle(T entity)
    {
        Dogrula(entity, yeniKayit: true);
        Repository.Ekle(entity);
    }

    public virtual void Guncelle(T entity)
    {
        Dogrula(entity, yeniKayit: false);
        Repository.Guncelle(entity);
    }

    public virtual void Sil(int id)
    {
        SilmeKontrolu(id);
        Repository.Sil(id);
    }

    /// <summary>Her servis kendi iş kurallarını burada uygulamak ZORUNDA.</summary>
    protected abstract void Dogrula(T entity, bool yeniKayit);

    /// <summary>İsteğe bağlı: silmeden önce yapılacak kontroller.</summary>
    protected virtual void SilmeKontrolu(int id) { }
}