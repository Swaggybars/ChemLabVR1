@echo off
setlocal
set "ADB=D:\UnityHub\Editor\6000.6.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"
set "APK=%~dp0Builds\Quest\ChemLabVR.apk"
if not exist "%ADB%" (
    echo Unity Android SDK aracini bulamadim. QUEST-KURULUM.md dosyasina bak.
    goto problem
)
if not exist "%APK%" (
    echo Builds\Quest\ChemLabVR.apk bulunamadi. Unity'den APK uret.
    goto problem
)
if /i "%~1"=="--check" (
    echo APK: "%APK%"
    "%ADB%" version
    exit /b
)
echo ChemLabVR - Quest USB kurulumu
echo Sadece hedef Quest gozluk USB ile bagli olsun.
echo Gozlukte USB hata ayiklama iznini onayla.
"%ADB%" devices -l
"%ADB%" -d shell getprop ro.product.model | findstr /i /c:"Quest"
if errorlevel 1 (
    echo Tek bir yetkili Quest bulunamadi. Kabloyu ve gozlukteki izinleri kontrol et.
    goto problem
)
echo APK: "%APK%"
choice /C EH /N /M "Bu Quest'e ChemLabVR kurulsun veya guncellensin mi? [E/H] "
if errorlevel 2 exit /b 0
if not errorlevel 1 exit /b 1
"%ADB%" -d install -r "%APK%"
if errorlevel 1 goto problem
echo Kurulum tamamlandi. Gozlukte Library - Unknown Sources - ChemLabVR1.
pause
exit /b 0

:problem
echo Ayrintilar icin QUEST-KURULUM.md dosyasina bak.
pause
exit /b 1
