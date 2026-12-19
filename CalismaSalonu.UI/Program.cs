using CalismaSalonu.Business;
using DevExpress.XtraEditors;

namespace CalismaSalonu.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        // Yakalanmamış hatalar programı çökertmesin, kullanıcıya mesaj gösterilsin
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (s, e) =>
            Mesaj.Hata("Beklenmeyen bir hata oluştu:\n\n" + e.Exception.Message);

        ApplicationConfiguration.Initialize();

        // DevExpress görünüm ayarları (son seçilen tema hatırlanır)
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);
        TemaAyarlari.Yukle();

        // Açılış ekranı: bu sırada veritabanı bağlantısı hazırlanır
        try
        {
            AcilisEkrani.Calistir("Veritabanı hazırlanıyor...", () =>
            {
                SalonService.VeritabaniniHazirla();   // ilk kurulumda veritabanını oluşturur
                new SalonService().Listele();
            });
        }
        catch (Exception ex)
        {
            Mesaj.Hata("Veritabanına bağlanılamadı. SQL Server LocalDB'nin kurulu olduğundan ve " +
                       "appsettings.json dosyasındaki bağlantı dizesinin doğru olduğundan emin olun.\n\n" +
                       (ex.InnerException?.Message ?? ex.Message));
            return;
        }

        using var giris = new GirisForm();
        if (giris.ShowDialog() == DialogResult.OK)
            Application.Run(new AnaForm());
    }
}
