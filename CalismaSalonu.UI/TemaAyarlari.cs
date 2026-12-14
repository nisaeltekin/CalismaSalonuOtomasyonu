using System.IO;
using DevExpress.LookAndFeel;

namespace CalismaSalonu.UI;

/// <summary>
/// Kullanıcının seçtiği tema ve renk paletini saklar; program bir sonraki açılışta aynı temayla başlar.
/// Ayar, kullanıcının AppData klasöründe küçük bir metin dosyasında tutulur (veritabanına yazılmaz).
/// </summary>
public static class TemaAyarlari
{
    private static readonly string Dosya = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Odak", "tema.txt");

    /// <summary>Kayıtlı temayı uygular; kayıt yoksa varsayılan WXI temasını kullanır.</summary>
    public static void Yukle()
    {
        try
        {
            if (File.Exists(Dosya))
            {
                var satirlar = File.ReadAllLines(Dosya);
                if (satirlar.Length >= 1 && !string.IsNullOrWhiteSpace(satirlar[0]))
                {
                    var palet = satirlar.Length >= 2 ? satirlar[1] : string.Empty;
                    UserLookAndFeel.Default.SetSkinStyle(satirlar[0], palet);
                    return;
                }
            }
        }
        catch
        {
            // Dosya bozuksa varsayılan temayla devam edilir
        }
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
    }

    public static void Kaydet()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Dosya)!);
            File.WriteAllLines(Dosya, new[]
            {
                UserLookAndFeel.Default.ActiveSkinName,
                UserLookAndFeel.Default.ActiveSvgPaletteName ?? string.Empty
            });
        }
        catch
        {
            // Tema kaydedilemezse program çalışmaya devam eder
        }
    }
}
