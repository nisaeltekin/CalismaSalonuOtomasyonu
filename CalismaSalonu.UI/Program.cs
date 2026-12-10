using DevExpress.LookAndFeel;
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

        // DevExpress görünüm ayarları
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        using var giris = new GirisForm();
        if (giris.ShowDialog() == DialogResult.OK)
            Application.Run(new AnaForm());
    }
}