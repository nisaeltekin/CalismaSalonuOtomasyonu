; Odak - Çalışma Salonu Otomasyonu kurulum betiği (Inno Setup 6)
; Kurulum dosyası "olustur.bat" ile oluşturulur. Elle derlemek için önce
; programın "yayin" klasörüne yayımlanmış olması gerekir.

#define UygulamaAdi "Odak"
#define UygulamaTamAdi "Odak - Çalışma Salonu Otomasyonu"
#define Surum "1.0.0"
#define Gelistiren "Nisanur Eltekin"
#define ExeAdi "CalismaSalonu.UI.exe"

[Setup]
AppId={{10260F1A-4F25-4E22-B810-B8EC17876AE2}
AppName={#UygulamaTamAdi}
AppVersion={#Surum}
AppVerName={#UygulamaAdi} {#Surum}
AppPublisher={#Gelistiren}
AppPublisherURL=https://github.com/nisaeltekin/CalismaSalonuOtomasyonu
DefaultDirName={autopf}\{#UygulamaAdi}
DefaultGroupName={#UygulamaAdi}
UninstallDisplayIcon={app}\{#ExeAdi}
SetupIconFile=..\CalismaSalonu.UI\odak.ico
OutputDir=cikti
OutputBaseFilename=Odak_Kurulum_{#Surum}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol oluştur"; GroupDescription: "Ek kısayollar:"

[Files]
; Yayımlanan program dosyaları (.NET çalışma zamanı dahil, ayrıca kurulum gerekmez)
Source: "yayin\*"; DestDir: "{app}"; Excludes: "appsettings.json"; Flags: ignoreversion recursesubdirs createallsubdirs
; Ayar dosyası örnekten oluşturulur (bağlantı dizesi: SQL Server LocalDB)
Source: "..\CalismaSalonu.UI\appsettings.example.json"; DestDir: "{app}"; DestName: "appsettings.json"; Flags: onlyifdoesntexist

[Icons]
Name: "{group}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; WorkingDir: "{app}"
Name: "{group}\{#UygulamaAdi} Kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#UygulamaAdi}"; Filename: "{app}\{#ExeAdi}"; WorkingDir: "{app}"; Tasks: masaustu

[Run]
Filename: "{app}\{#ExeAdi}"; Description: "Odak'ı şimdi başlat"; Flags: nowait postinstall skipifsilent

[Code]
// Program verileri SQL Server LocalDB'de tutulur. LocalDB kurulu değilse kullanıcı uyarılır.
function LocalDbKuruluMu(): Boolean;
var
  Surumler: TArrayOfString;
begin
  Result := RegGetSubkeyNames(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions', Surumler)
            and (GetArrayLength(Surumler) > 0);
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  if not LocalDbKuruluMu() then
    Result := MsgBox('Bu bilgisayarda SQL Server Express LocalDB bulunamadı.' #13#10 #13#10 +
      'Odak verilerini LocalDB üzerinde saklar. Kurulumdan sonra programı çalıştırmadan önce ' +
      'SQL Server Express LocalDB''yi kurmanız gerekir (Visual Studio ile birlikte gelir).' #13#10 #13#10 +
      'Kuruluma yine de devam edilsin mi?', mbConfirmation, MB_YESNO) = IDYES;
end;
