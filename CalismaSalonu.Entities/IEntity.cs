namespace CalismaSalonu.Entities;

/// <summary>
/// Veritabanına kaydedilen tüm varlıkların uyduğu sözleşme.
/// Generic repository (IRepository&lt;T&gt;) bu arayüzü kısıt olarak kullanacak.
/// </summary>
public interface IEntity
{
    int Id { get; set; }
}