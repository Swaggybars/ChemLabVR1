@echo off
setlocal
set "ADB=D:\UnityHub\Editor\6000.6.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"
set "APK=%~dp0Builds\Quest\ChemLabVR.apk"
if not exist "%ADB%" (
    echo Unity Android SDK aracini bulamadim. QUEST-KURULUM.md dosyasina bak.
    goto problem
)
if /i "%~1"=="--device" goto detect
if not exist "%APK%" (
    echo Builds\Quest\ChemLabVR.apk bulunamadi. Baglantiyi sinamak icin Quest-Kur.cmd --device kullan.
    goto problem
)
if /i "%~1"=="--check" (
    echo APK: "%APK%"
    "%ADB%" version
    exit /b
)
:detect
echo ChemLabVR - Quest USB kontrolu
echo Sadece hedef Quest gozluk USB ile bagli olsun.
echo Gozlukte USB hata ayiklama iznini onayla.
"%ADB%" devices -l
if errorlevel 1 goto problem
rem -d selects USB only. Match both a state and "error: device ..." from ADB.
set "STATE="
for /f "tokens=1-3" %%A in ('call "%ADB%" -d get-state 2^>^&1') do (
    if "%%A"=="device" set "STATE=ready"
    if "%%A"=="unauthorized" set "STATE=permission"
    if "%%A"=="offline" set "STATE=offline"
    if "%%A %%B"=="error: no" set "STATE=missing"
    if "%%A %%B"=="error: more" set "STATE=multiple"
    if "%%A %%B %%C"=="error: device unauthorized." set "STATE=permission"
    if "%%A %%B %%C"=="error: device unauthorized" set "STATE=permission"
    if "%%A %%B %%C"=="error: device offline" set "STATE=offline"
)
if "%STATE%"=="missing" (
    echo USB uzerinden ADB cihazi yok. Air Link tek basina yeterli olmaz.
    echo Veri kablosu ve baska bir USB portu dene. Meta Horizon'da Developer Mode acik olmali.
    goto retry
)
if "%STATE%"=="permission" (
    echo Gozluk USB izni bekliyor. Gozlugu tak ve Allow USB debugging sorusunu onayla.
    echo Dosya erisimi izni ayridir.
    goto retry
)
if "%STATE%"=="offline" (
    echo USB cihazi cevrimdisi. Gozlugu uyandir, kilidi ac ve kabloyu yeniden tak.
    goto retry
)
if "%STATE%"=="multiple" (
    echo Birden fazla USB cihazi var. Diger Android cihazlarinin kablosunu cikar.
    goto retry
)
if not "%STATE%"=="ready" (
    "%ADB%" -d get-state
    goto retry
)
"%ADB%" -d shell getprop ro.product.model | findstr /i /c:"Quest"
if errorlevel 1 (
    echo USB cihazi var ancak Quest modeli dogrulanamadi. Hedef cihazi kontrol et.
    goto retry
)
echo Quest USB baglantisi ve hata ayiklama izni hazir.
if /i "%~1"=="--device" exit /b 0
echo APK: "%APK%"
choice /C EH /N /M "Bu Quest'e ChemLabVR kurulsun veya guncellensin mi? [E/H] "
if errorlevel 2 exit /b 0
if not errorlevel 1 exit /b 1
"%ADB%" -d install -r "%APK%"
if errorlevel 1 goto problem
echo Kurulum tamamlandi. Gozlukte Library - Unknown Sources - ChemLabVR1.
pause
exit /b 0

:retry
if /i "%~1"=="--device" exit /b 1
choice /C EH /N /M "Baglantiyi tekrar kontrol edelim mi? [E/H] "
if errorlevel 2 exit /b 1
if errorlevel 1 goto detect
exit /b 1

:problem
echo Ayrintilar icin QUEST-KURULUM.md dosyasina bak.
pause
exit /b 1
