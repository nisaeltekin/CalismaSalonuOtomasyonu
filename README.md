# Odak · Çalışma Salonu Otomasyonu

Bir çalışma salonunun günlük işleyişini yöneten masaüstü uygulaması: üyeler, paket satışı, iki salonda 250 masalık görsel kat planı, masaya giriş/çıkış, rezervasyonlar, ödemeler, raporlar ve yerel çalışan bir yapay zeka asistanı.

Nesne Tabanlı Programlama dersi dönem projesi olarak C#, Windows Forms ve DevExpress ile geliştirilmiştir.

![Salon planı](docs/ekran/salon-plani.png)

## Özellikler

**Salon**
- İki salon (Sessiz Salon 150 masa, Grup Çalışma Salonu 100 masa) için ölçeklenen, görsel kat planı
- Masaların anlık durumu renklerle: boş, dolu, 1 saat içinde rezerve, gün içinde rezervasyonu var
- Masaya tıklayarak giriş, çıkış ve rezervasyon
- Aktif oturumlar listesi, tahmini ücret ve toplam

**Üyeler ve paketler**
- Üye kaydı, düzenleme, arama ve Excel'e aktarma
- Saatlik paket (çıkışta süreye göre ücret) ve süreli paketler (günlük, haftalık, aylık)
- Süreli paket üyenin masaya ilk oturduğu anda başlar; masa paket bitene kadar üyeye ayrılır ve süre dolunca otomatik boşalır
- Paket değiştirme veya uzatma; üye o an salondaysa oturumu yeni pakete otomatik aktarılır
- Paket türüne göre renklendirilmiş liste, bitişi yaklaşan paketlerin vurgulanması

**Rezervasyonlar**
- Tek günlük veya çok günlük (31 güne kadar) rezervasyon
- Çakışma kontrolleri (masa, üye, paketli üyeye ayrılmış masa)
- Geldi (masaya oturtur), gelmedi ve iptal işlemleri

**Raporlar**
- Ödemeler listesi (gruplanabilir), günlük gelir, ödeme yöntemleri, paket ve kullanım gelirleri
- Excel'e aktarma, yazdırma ve PDF
- Dashboard: doluluk, gelir, aktif abone, bekleyen rezervasyon kutuları, gelir ve yoğunluk grafikleri

**Yapay zeka (Ollama, yerel model)**
- Salonun güncel verisine dayanarak sorulara cevap veren asistan
- Doğal dille işlem: "Ayşe Kaya için yarın 14-18 arası sessiz salonda cam kenarı bir masa ayır" → yapay zeka isteği anlar, uygun masayı program seçer, görevli onaylayınca işlem iş kurallarıyla yapılır
- Paket danışmanı: üyenin son 30 günlük kullanımını her paketle fiyatlar, yapay zeka en avantajlı paketi açıklar
- Dashboard verilerinin yapay zeka ile yorumlanması

**Yönetim**
- Paket, personel, salon ve masa yönetimi (yalnızca yönetici)
- Rol tabanlı yetki (yönetici / görevli), SHA-256 ile saklanan şifreler
- Sunum ve test için tek tuşla 30 günlük örnek veri oluşturma ve silme

## Kullanılan teknolojiler

| Alan | Teknoloji |
|---|---|
| Dil ve platform | C#, .NET 10, Windows Forms |
| Arayüz | DevExpress WinForms 26.1 (Ribbon, Grid, LayoutControl, Charts, DocumentManager) |
| Veritabanı | SQL Server LocalDB |
| Veri erişimi | Entity Framework Core 10 (Code First, migration) |
| Yapay zeka | Ollama, `gemma4:e4b` modeli (bilgisayarda yerel çalışır, internet gerekmez) |
| Sürüm kontrolü | Git, GitHub |

## Mimari

Proje dört katmandan oluşur; her katman yalnızca altındakini tanır.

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

## Nesne tabanlı programlama kullanımı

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

## Veritabanı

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

## Kurulum

### Kurulum dosyası ile (önerilen)

1. [Releases](https://github.com/nisaeltekin/CalismaSalonuOtomasyonu/releases) bölümünden `Odak_Kurulum_1.0.0.exe` dosyasını indirip çalıştırın.
2. Kurulum yardımcısındaki adımları izleyin. Kurulum .NET çalışma ortamını içerir; bilgisayarda yalnızca **SQL Server Express LocalDB** bulunmalıdır (kurulum programı bulamazsa uyarır).
3. Program ilk açılışta veritabanını kendisi oluşturur.

Kurulum dosyası Inno Setup 6 ile `kurulum\olustur.bat` çalıştırılarak yeniden üretilebilir (betik: `kurulum/Odak.iss`).

### Kaynak koddan

**Gereksinimler**
- Windows 10 veya 11
- Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü) ve .NET 10 SDK
- SQL Server LocalDB (Visual Studio ile birlikte kurulur)
- DevExpress WinForms 26.1 (lisans veya deneme sürümü)
- Yapay zeka özellikleri için [Ollama](https://ollama.com) ve `gemma4:e4b` modeli

**Adımlar**

1. Depoyu klonlayın:
   ```
   git clone https://github.com/nisaeltekin/CalismaSalonuOtomasyonu.git
   cd CalismaSalonuOtomasyonu
   ```
2. `CalismaSalonu.UI` klasöründeki `appsettings.example.json` dosyasını kopyalayıp adını `appsettings.json` yapın. Bağlantı dizesi ve Ollama ayarları bu dosyadadır; dosya `.gitignore` ile repoya yüklenmez.
3. Veritabanı ilk açılışta otomatik olarak oluşturulur. İsterseniz elle de oluşturabilirsiniz:
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef database update --project CalismaSalonu.DataAccess --startup-project CalismaSalonu.UI
   ```
4. Yapay zeka için modeli indirin (isteğe bağlı):
   ```
   ollama pull gemma4:e4b
   ```
5. `CalismaSalonuOtomasyonu.slnx` çözümünü Visual Studio ile açıp `CalismaSalonu.UI` projesini çalıştırın.

**Varsayılan giriş:** kullanıcı adı `admin`, şifre `admin123`

Sunum için Yönetim → **Örnek Veri Oluştur** ile son 30 güne ait örnek üye, oturum, ödeme ve rezervasyonlar eklenebilir; **Örnek Veriyi Sil** yalnızca bu kayıtları kaldırır.

## Proje raporu

Proje raporu: [Odak_Final_Raporu.pdf](docs/Odak_Final_Raporu.pdf) · [Word](docs/Odak_Final_Raporu.docx) · [Küçük boyutlu PDF](docs/Odak_Final_Raporu_Kucuk.pdf) (GitHub önizlemesi büyük dosyayı göstermezse)

## Ekran görüntüleri

| | |
|---|---|
| ![Giriş](docs/ekran/giris.png) | ![Üyeler](docs/ekran/uyeler.png) |
| Giriş ekranı | Üyeler |
| ![Rezervasyonlar](docs/ekran/rezervasyonlar.png) | ![Dashboard](docs/ekran/dashboard.png) |
| Rezervasyonlar | Dashboard |
| ![Asistan](docs/ekran/asistan.png) | ![Raporlar](docs/ekran/raporlar.png) |
| Salon asistanı | Raporlar |

## Klavye kısayolları

| Kısayol | İşlev |
|---|---|
| F5 | Açık ekranı yeniler |
| Ctrl+N | Açık ekranda yeni kayıt |
| Enter | Pencerede kaydeder |
| Esc | Pencereyi kapatır |

## Proje yapısı

```
CalismaSalonuOtomasyonu/
├── CalismaSalonu.Entities/     varlık sınıfları
├── CalismaSalonu.DataAccess/   DbContext, repository'ler, migration'lar
├── CalismaSalonu.Business/     servisler, iş kuralları, yapay zeka
├── CalismaSalonu.UI/           DevExpress arayüzü
├── kurulum/                    kurulum dosyası betiği (Inno Setup)
└── docs/
    ├── Odak_Final_Raporu.pdf   proje raporu (ayrıca .docx)
    ├── ciktilar/               örnek PDF çıktıları
    └── ekran/                  ekran görüntüleri
```

## Geliştiren

Nisanur Eltekin · Nesne Tabanlı Programlama dönem projesi, 2026
