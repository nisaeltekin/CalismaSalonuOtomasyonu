@echo off
chcp 65001 >nul
rem Odak kurulum dosyasini (setup .exe) olusturur.
rem Gerekenler: .NET SDK ve Inno Setup 6 (winget install JRSoftware.InnoSetup)
cd /d "%~dp0"

echo [1/2] Program yayimlaniyor...
if exist yayin rmdir /s /q yayin
dotnet publish ..\CalismaSalonu.UI\CalismaSalonu.UI.csproj -c Release -r win-x64 --self-contained true -o yayin
if errorlevel 1 goto hata

echo [2/2] Kurulum dosyasi olusturuluyor...
set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" (
    echo Inno Setup 6 bulunamadi. Kurmak icin: winget install JRSoftware.InnoSetup
    goto hata
)
"%ISCC%" Odak.iss
if errorlevel 1 goto hata

echo.
echo Tamamlandi: %~dp0cikti\Odak_Kurulum_1.0.0.exe
exit /b 0

:hata
echo.
echo Kurulum dosyasi olusturulamadi.
exit /b 1
