using CalismaSalonu.Business;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

/// <summary>
/// Kullanıcıya gösterilen tüm mesajlar buradan geçer.
/// Dene() metodu iş kuralı / doğrulama hatalarını uyarı, beklenmeyenleri hata olarak gösterir.
/// </summary>
public static class Mesaj
{
    public static void Bilgi(string mesaj) =>
        XtraMessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Uyari(string mesaj) =>
        XtraMessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Hata(string mesaj) =>
        XtraMessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Onay(string mesaj) =>
        XtraMessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>İşlemi güvenli şekilde çalıştırır. Başarılıysa true döner.</summary>
    public static bool Dene(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (IsKuraliException ex)
        {
            Uyari(ex.Message);
        }
        catch (ArgumentException ex)
        {
            Uyari(ex.Message);
        }
        catch (Exception ex)
        {
            var detay = ex.InnerException?.Message ?? ex.Message;
            Hata("Beklenmeyen bir hata oluştu:\n\n" + detay);
        }
        return false;
    }
}