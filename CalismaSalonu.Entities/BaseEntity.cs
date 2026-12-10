namespace CalismaSalonu.Entities;

/// <summary>
/// Tüm varlıkların ortak alanlarını tutan soyut temel sınıf.
/// Aktif alanı "yumuşak silme" (soft delete) için kullanılır:
/// kayıtlar fiziksel olarak silinmez, pasife çekilir.
/// </summary>
public abstract class BaseEntity : IEntity
{
    public int Id { get; set; }
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public bool Aktif { get; set; } = true;
}