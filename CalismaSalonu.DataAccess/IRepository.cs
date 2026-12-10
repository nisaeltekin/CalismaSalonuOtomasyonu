using System.Linq.Expressions;
using CalismaSalonu.Entities;

namespace CalismaSalonu.DataAccess;

/// <summary>
/// Tüm varlıklar için ortak veri erişim sözleşmesi.
/// T, IEntity'yi uygulayan herhangi bir sınıf olabilir (generic kısıt).
/// </summary>
public interface IRepository<T> where T : class, IEntity
{
    List<T> GetirTumu(bool sadeceAktifler = true);
    T? GetirId(int id);
    List<T> Bul(Expression<Func<T, bool>> kosul);
    bool VarMi(Expression<Func<T, bool>> kosul);
    void Ekle(T entity);
    void Guncelle(T entity);
    void Sil(int id);
}