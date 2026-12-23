@echo off
setlocal DisableDelayedExpansion
title ChemLabVR - Quest
set "ADB=D:\UnityHub\Editor\6000.6.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"
set "APK=%~dp0Builds\Quest\ChemLabVR.apk"
if exist "%~dp0Dosyalar\" (
    set "ADB=%~dp0Dosyalar\adb.exe"
    set "APK=%~dp0Dosyalar\ChemLabVR.apk"
)
if not exist "%ADB%" (
    echo ADB bulunamadi. Kurulum klasorunu tum dosyalariyla birlikte kullan.
    goto problem
)
if /i "%~1"=="--device" goto detect
if not exist "%APK%" (
    echo APK bulunamadi: "%APK%"
    goto problem
)
if /i "%~1"=="--check" (
    echo APK: "%APK%"
    "%ADB%" version
    exit /b
)
:detect
echo.
echo [1/3] Quest baglantisi kontrol ediliyor.
echo Gozlugu ac ve USB veri kablosuyla bagla. Diger Android cihazlarini ayir.
echo Gozlukte "Allow USB debugging?" sorusuna izin ver.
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
rem Keep subsequent commands on the same verified headset, even after a cable swap.
set "TARGET="
for /f "tokens=1" %%S in ('call "%ADB%" -d get-serialno ^| findstr /r /x "[A-Za-z0-9_-][A-Za-z0-9_-]*"') do set "TARGET=%%S"
if not defined TARGET goto retry
if /i "%TARGET%"=="unknown" goto retry
"%ADB%" -s "%TARGET%" shell getprop ro.product.model | findstr /i /c:"Quest"
if errorlevel 1 (
    echo USB cihazi var ancak Quest modeli dogrulanamadi. Hedef cihazi kontrol et.
    goto retry
)
echo Quest USB baglantisi ve hata ayiklama izni hazir.
if /i "%~1"=="--device" exit /b 0
echo.
echo [2/3] E = Kur ve ac     A = Sadece kurulu oyunu ac     H = Iptal
choice /C EAH /N /M "Secimin: "
if errorlevel 3 exit /b 0
if errorlevel 2 goto launch
if not errorlevel 1 exit /b 1
echo Kuruluyor. Kabloyu cikarma.
"%ADB%" -s "%TARGET%" install -r "%APK%"
if errorlevel 1 (
    echo Kurulum basarisiz. Yukaridaki hata kodunu not et. Eski uygulamayi silme.
    goto problem
)
echo Kurulum tamamlandi.
:launch
echo [3/3] Gozlugu tak. ChemLabVR1 aciliyor.
"%ADB%" -s "%TARGET%" shell pm path com.chemlabvr.laboratory | findstr /b /c:"package:" >nul
if errorlevel 1 (
    echo Uygulama dogrulanamadi. Baglantiyi kontrol et. Kurulu degilse E ile kur.
    goto problem
)
"%ADB%" -s "%TARGET%" shell am start -n com.chemlabvr.laboratory/com.unity3d.player.UnityPlayerGameActivity
if errorlevel 1 goto manual
echo Ana menu gorunurse USB kablosunu cikarabilirsin.
:manual
echo Elle acmak icin: Library - Unknown Sources - ChemLabVR1.
pause
exit /b 0

:retry
if /i "%~1"=="--device" exit /b 1
choice /C EH /N /M "Baglantiyi tekrar kontrol edelim mi? [E/H] "
if errorlevel 2 exit /b 1
if errorlevel 1 goto detect
exit /b 1

:problem
if /i "%~1"=="--device" exit /b 1
if /i "%~1"=="--check" exit /b 1
echo Klasordeki kurulum rehberine bak.
pause
exit /b 1
