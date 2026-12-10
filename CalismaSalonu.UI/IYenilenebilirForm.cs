namespace CalismaSalonu.UI;

/// <summary>
/// Sekmesine geri dönüldüğünde verilerini yenileyen formların uyduğu sözleşme.
/// AnaForm, aktif sekme değişince bu arayüzü uygulayan formun Yenile() metodunu çağırır.
/// </summary>
public interface IYenilenebilirForm
{
    void Yenile();
}