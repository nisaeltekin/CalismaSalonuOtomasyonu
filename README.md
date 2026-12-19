<div align="center">

<img src="docs/logo.svg" width="96" alt="Odak logosu">

# Odak

**Çalışma salonunuzu tek ekrandan yönetin.**<br>
250 masa, 2 salon, görsel kat planı ve bilgisayarınızda çalışan bir yapay zeka asistanı.

<table>
<tr>
<td align="center" width="290">
<a href="https://github.com/nisaeltekin/CalismaSalonuOtomasyonu/releases/latest"><img src="https://img.shields.io/badge/%C4%B0ND%C4%B0R-KURULUM%20DOSYASI-2EA44F?style=for-the-badge&logo=windows&logoColor=white&labelColor=555555" alt="Kurulum dosyasını indir"></a><br>
<b>Programı bilgisayarına kur</b><br>
<sub>Windows için tek dosyalık kurulum (Odak_Kurulum_1.0.0.exe)</sub>
</td>
<td align="center" width="290">
<a href="docs/Odak_Final_Raporu.pdf"><img src="https://img.shields.io/badge/RAPOR-PROJE%20RAPORU-2F6DB5?style=for-the-badge&logo=adobeacrobatreader&logoColor=white&labelColor=555555" alt="Proje raporunu oku"></a><br>
<b>Final raporunu oku</b><br>
<sub>Analiz, UML diyagramları, tüm formlar ve kurulum (PDF)</sub>
</td>
<td align="center" width="290">
<a href="#-ekran-görüntüleri"><img src="https://img.shields.io/badge/G%C3%96RSELLER-EKRAN%20G%C3%96R%C3%9CNT%C3%9CLER%C4%B0-8250DF?style=for-the-badge&labelColor=555555" alt="Ekran görüntülerine git"></a><br>
<b>Uygulamayı yakından gör</b><br>
<sub>Salon planı, Dashboard, üyeler, asistan ve daha fazlası</sub>
</td>
</tr>
</table>

</div>

<br>

![Odak ana ekranı ve salon planı](docs/ekran/salon-plani.png)

## ✨ Neden Odak?

Çalışma salonlarında hangi masanın boş olduğu, kimin paketinin ne zaman bittiği ve bugün ne kadar gelir elde edildiği çoğu zaman kâğıtta ya da dağınık tablolarda takip edilir. Odak bunların hepsini tek bir uygulamada toplar:

| | |
|---|---|
| 🗺️ **Görsel kat planı** | İki salondaki 250 masa gerçek yerleşimiyle çizilir. Boş, dolu ve rezerve masalar renklerle anında görünür, masaya tıklayarak giriş ya da rezervasyon yapılır. |
| ⏱️ **Akıllı paketler** | Saatlik pakette ücret çıkışta otomatik hesaplanır. Günlük, haftalık ve aylık paketler üye masaya ilk oturduğunda başlar, masa paket bitene kadar üyeye ayrılır. |
| 📅 **Hatasız rezervasyon** | Tek veya çok günlü rezervasyon. Çakışan kayıtlar iş kurallarıyla engellenir, "geldi" diyince üye doğrudan masasına oturur. |
| 📊 **Anlık raporlar** | Dashboard, gelir ve yoğunluk grafikleri, ödeme raporları. Tek tıkla PDF ve Excel çıktısı. |
| 🤖 **Yerel yapay zeka** | Salonun güncel verisiyle soruları cevaplar, doğal dille yazılan işlemleri görevli onayıyla yapar. Veriler bilgisayardan dışarı çıkmaz, API anahtarı gerekmez. |
| 🔐 **Güvenli kullanım** | Yönetici ve görevli rolleri, SHA-256 ile saklanan şifreler, silinmeyen geçmiş kayıtlar. |

## 🤖 Yapay zeka asistanı

> **Görevli:** Ömer Yıldırım için yarın 14-18 arası sessiz salonda cam kenarı bir masa ayır
>
> **Asistan:** İsteği anladım. Sağdaki işlem kartını kontrol edip onaylayın.

Yapay zeka yalnızca cümleyi anlar. **Uygun masayı program seçer**, işlem görevli onayladıktan sonra tüm iş kurallarından geçerek yapılır. Böylece model yanılsa bile hatalı bir kayıt oluşmaz.

![Asistan ile doğal dilde işlem](docs/ekran/asistan-islem.png)

Asistan ayrıca salonla ilgili soruları cevaplar ("Şu an salonda kaç kişi var?"), **paket danışmanı** ile üyenin son 30 günlük kullanımına en uygun paketi bulur ve Dashboard verilerini yorumlar. Model [Ollama](https://ollama.com) üzerinde yerel çalışan `gemma4:e4b`'dir.

## 🚀 Hızlı başlangıç

1. [Releases](https://github.com/nisaeltekin/CalismaSalonuOtomasyonu/releases/latest) bölümünden **`Odak_Kurulum_1.0.0.exe`** dosyasını indirip çalıştırın.
2. Programı açın. Veritabanı ilk açılışta kendiliğinden oluşturulur.
3. Kullanıcı adı **`admin`**, şifre **`admin123`** ile giriş yapın. Yönetim → **Örnek Veri Oluştur** ile 30 günlük deneme verisi ekleyebilirsiniz.

> Bilgisayarda **SQL Server Express LocalDB** bulunmalıdır (Visual Studio ile birlikte gelir). Yapay zeka özellikleri için ayrıca Ollama kurulup `ollama pull gemma4:e4b` çalıştırılmalıdır.

<details>
<summary><b>Kaynak koddan çalıştırma</b></summary>

<br>

**Gereksinimler:** Windows 10/11, Visual Studio 2026 (".NET masaüstü geliştirme"), .NET 10 SDK, SQL Server LocalDB, DevExpress WinForms 26.1 (lisans veya deneme sürümü)

1. Depoyu klonlayın:
   ```
   git clone https://github.com/nisaeltekin/CalismaSalonuOtomasyonu.git
   cd CalismaSalonuOtomasyonu
   ```
2. `CalismaSalonu.UI` klasöründeki `appsettings.example.json` dosyasını kopyalayıp adını `appsettings.json` yapın. Bağlantı dizesi ve Ollama ayarları bu dosyadadır; dosya `.gitignore` ile repoya yüklenmez.
3. `CalismaSalonuOtomasyonu.slnx` çözümünü Visual Studio ile açıp `CalismaSalonu.UI` projesini çalıştırın. Veritabanı ilk açılışta oluşturulur. İsterseniz elle de oluşturabilirsiniz:
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef database update --project CalismaSalonu.DataAccess --startup-project CalismaSalonu.UI
   ```
4. Kurulum dosyasını yeniden üretmek için Inno Setup 6 kurulu olmalıdır: `kurulum\olustur.bat`

</details>

## 🖼 Ekran görüntüleri

| | |
|---|---|
| ![Giriş](docs/ekran/giris.png) | ![Dashboard](docs/ekran/dashboard.png) |
| **Giriş ekranı** | **Dashboard** |
| ![Üyeler](docs/ekran/uyeler.png) | ![Rezervasyonlar](docs/ekran/rezervasyonlar.png) |
| **Üyeler** (paket türüne göre renkli) | **Rezervasyonlar** |
| ![Asistan](docs/ekran/asistan.png) | ![Raporlar](docs/ekran/raporlar.png) |
| **Salon asistanı** | **Raporlar** (PDF ve Excel çıktısı) |

Tüm ekranlar ve açıklamaları [proje raporunda](docs/Odak_Final_Raporu.pdf) yer almaktadır. Örnek PDF çıktıları: [docs/ciktilar](docs/ciktilar)

## 🧱 Mimari

Proje dört katmandan oluşur; her katman yalnızca altındakini tanır. Arayüz veritabanına hiç dokunmaz, her işlem iş katmanındaki servislerden geçer.

```mermaid
flowchart LR
    UI["CalismaSalonu.UI<br/>DevExpress formları"] --> BL["CalismaSalonu.Business<br/>servisler, iş kuralları, yapay zeka"]
    BL --> DAL["CalismaSalonu.DataAccess<br/>DbContext, repository'ler"]
    DAL --> ENT["CalismaSalonu.Entities<br/>varlık sınıfları"]
    BL --> ENT
    UI --> ENT
    DAL --> DB[("SQL Server LocalDB")]
    BL --> AI(["Ollama"])
```

| Katman | İçerik |
|---|---|
| Entities | Varlık sınıfları, kalıtım hiyerarşileri, enum'lar, nesne içi doğrulama |
| DataAccess | `CalismaSalonuContext`, generic repository, özel repository'ler, başlangıç verileri, migration'lar |
| Business | Servisler (`UyeService`, `OturumService`, `RezervasyonService` ...), özel istisnalar, yapay zeka servisleri |
| UI | Ribbon ana form, listeler, düzenleme pencereleri, salon planı çizimi |

## 🧩 Nesne tabanlı programlama

| Kavram | Projedeki karşılığı |
|---|---|
| Sınıf ve nesne | 10 varlık sınıfı, servisler, formlar |
| Kapsülleme | Alanlar `private`, doğrulama property'lerin `set` bloklarında (`Kisi.Telefon`, `Uye.TcKimlikNo`, `Odeme.Tutar`); `Oturum.Kapat()` kendi kurallarını korur |
| Kalıtım | `BaseEntity` → tüm varlıklar; `Kisi` → `Uye`, `Personel`; `AbonelikPaketi` → `SaatlikPaket`, `SureliPaket`; `ListeFormu<T>` → `PaketlerForm`, `PersonelForm`, `MasalarForm` |
| Çok biçimlilik | `AbonelikPaketi.OturumUcretiHesapla()` ve `BitisTarihiHesapla()` her paket türünde farklı çalışır; çıkışta paket türü bilinmeden aynı metot çağrılır. Salon planında `CizimOgesi` alt sınıfları kendini çizer |
| Soyut sınıf ve arayüz | `Kisi`, `AbonelikPaketi`, `BaseEntity`, `ListeFormu<T>` soyut; `IEntity`, `IRepository<T>`, `IYapayZekaServisi`, `IYenilenebilirForm`, `IYeniKayitEkrani` arayüz |
| Generic yapılar | `IRepository<T>`, `GenericRepository<T>`, `BaseService<T>`, `ListeFormu<TSatir>` |
| Koleksiyonlar ve LINQ | Varlıklar arası `ICollection<T>` ilişkileri, raporlarda LINQ gruplama ve toplama |
| İstisna yönetimi | `IsKuraliException` ve alt sınıfları (`MasaDoluException`, `RezervasyonCakismaException`, `GecerliAbonelikYokException`, `YetkisizIslemException`); arayüzde tek noktadan `Mesaj.Dene()` |
| Bağımlılıkların gevşek tutulması | Asistan sınıfları `IYapayZekaServisi` arayüzünü alır; Ollama yerine başka bir sağlayıcı takılabilir |

## 🗄️ Veritabanı

```mermaid
erDiagram
    PERSONEL ||--o{ ODEME : alir
    UYE ||--o{ UYE_ABONELIK : satin_alir
    UYE ||--o{ OTURUM : oturur
    UYE ||--o{ REZERVASYON : yapar
    UYE ||--o{ ODEME : oder
    ABONELIK_PAKETI ||--o{ UYE_ABONELIK : turu
    UYE_ABONELIK ||--o{ OTURUM : kapsar
    UYE_ABONELIK ||--o{ ODEME : icin
    SALON ||--o{ MASA : icerir
    SALON ||--o{ PLAN_OGESI : cizimi
    MASA ||--o{ OTURUM : kullanilir
    MASA ||--o{ REZERVASYON : ayrilir
    OTURUM ||--o{ ODEME : ucreti
```

- Paket türleri tek tabloda tutulur (TPH, `PaketTuru` ayırt edici sütunu)
- Kayıtlar fiziksel olarak silinmez, `Aktif` alanıyla pasife alınır (soft delete)
- İlişkilerde silme kısıtlıdır (Restrict); TC kimlik no, kullanıcı adı ve salon içindeki masa numarası benzersizdir

- Paket türleri tek tabloda tutulur (TPH, `PaketTuru` ayırt edici sütunu)
- Kayıtlar fiziksel olarak silinmez, `Aktif` alanıyla pasife alınır (soft delete)
- İlişkilerde silme kısıtlıdır (Restrict); TC kimlik no, kullanıcı adı ve salon içindeki masa numarası benzersizdir

## 🛠 Kullanılan teknolojiler

![C#](https://img.shields.io/badge/C%23-14-512BD4?logo=dotnet&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![DevExpress](https://img.shields.io/badge/DevExpress-WinForms%2026.1-FF7200)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?logo=microsoftsqlserver&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-10-512BD4)
![Ollama](https://img.shields.io/badge/Yapay%20zeka-Ollama%20%C2%B7%20yerel-000000?logo=ollama&logoColor=white)

| Alan | Teknoloji |
|---|---|
| Dil ve platform | C#, .NET 10, Windows Forms |
| Arayüz | DevExpress WinForms 26.1 (Ribbon, Grid, LayoutControl, Charts, DocumentManager) |
| Veritabanı | SQL Server LocalDB |
| Veri erişimi | Entity Framework Core 10 (Code First, migration) |
| Yapay zeka | Ollama, `gemma4:e4b` modeli (bilgisayarda yerel çalışır, internet gerekmez) |
| Kurulum | Inno Setup 6 |
| Sürüm kontrolü | Git, GitHub |

<details>
<summary><b>Klavye kısayolları ve proje yapısı</b></summary>

<br>

| Kısayol | İşlev |
|---|---|
| F5 | Açık ekranı yeniler |
| Ctrl+N | Açık ekranda yeni kayıt |
| Enter | Pencerede kaydeder |
| Esc | Pencereyi kapatır |

```
CalismaSalonuOtomasyonu/
├── CalismaSalonu.Entities/     varlık sınıfları
├── CalismaSalonu.DataAccess/   DbContext, repository'ler, migration'lar
├── CalismaSalonu.Business/     servisler, iş kuralları, yapay zeka
├── CalismaSalonu.UI/           DevExpress arayüzü
├── kurulum/                    kurulum dosyası betiği (Inno Setup)
└── docs/
    ├── Odak_Final_Raporu.pdf   proje raporu (ayrıca .docx ve küçük boyutlu PDF)
    ├── ciktilar/               örnek PDF çıktıları
    └── ekran/                  ekran görüntüleri
```

</details>

## 📄 Proje raporu

[Odak_Final_Raporu.pdf](docs/Odak_Final_Raporu.pdf) · [Word](docs/Odak_Final_Raporu.docx) · [Küçük boyutlu PDF](docs/Odak_Final_Raporu_Kucuk.pdf) (GitHub önizlemesi büyük dosyayı göstermezse)

---

<div align="center">

**Nisanur Eltekin** · Fırat Üniversitesi Teknoloji Fakültesi, Yazılım Mühendisliği<br>
YMH219 Nesne Tabanlı Programlama dönem projesi · 2026

</div>
