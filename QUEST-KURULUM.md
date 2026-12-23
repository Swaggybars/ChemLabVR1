# ChemLabVR · Quest 3 kurulum kılavuzu

**Gözlükte uygulama adı ChemLabVR1.** Kurulum aracının kullandığı dosya `D:\UnityHub\Projects\ChemLabVR1\Builds\Quest\ChemLabVR.apk`. Paket kimliği `com.chemlabvr.laboratory`. Bu dosya son derlemenin içeriğini taşır. Unity projesindeki yeni değişiklikleri otomatik olarak almaz.

APK, Unity'nin Android için ürettiği kurulum paketidir. Quest 3 uygulamayı kendi donanımında çalıştırır. USB'yi kurulum ve hata ayıklama için kullanıyoruz. Kurulum bittikten sonra kabloyu çıkarıp uygulamayı Unity ve Meta XR Simulator kapalıyken açabilirsin. Quest Link oturumu başlatman gerekmez.

## 1. Gözlük gününden önce

- **Yetkiyi kontrol et.** [Meta'nın cihaz hazırlama kılavuzuna](https://developers.meta.com/vr/documentation/native/android/mobile-device-setup/) göre geliştirici modunu açacak kişi en az 18 yaşında olmalı, doğrulanmış Meta hesabına ve doğrulanmış bir geliştirici kuruluşuna üyeliğe sahip olmalı. Okul cihazında cihaz yöneticisi veya danışman öğretmenle önceden görüş. Hesap ya da okul kısıtlaması varsa yetkili kişiyle ilerle.
- **Telefonu doğru kişi hazırlasın.** Gözlükle eşleştirilmiş Meta Horizon uygulamasına erişim gerekebilir. Geliştirici modu zaten açıksa yeniden hesap veya kuruluş açmaya gerek yok.
- **Windows sürücüsünü hazırla.** [Oculus ADB Drivers](https://developers.meta.com/vr/downloads/package/oculus-adb-drivers/) arşivini indir, ayıkla ve `android_winusb.inf` dosyasına sağ tıklayıp **Yükle** seç. Windows 11'de önce **Daha fazla seçenek göster** gerekebilir. Okul bilgisayarında sürücü kurulumu için yetkili kişiden destek al.
- **Kabloyu hazırla.** Veri aktarabilen bir USB-C kablosu ve mümkünse yedek kablo getir. Yalnızca şarj kablosuyla kurulum çalışmaz.
- **Bilgisayarı kontrol et.** Bu projede Unity'nin Android SDK'sındaki ADB kullanılabilir. Proje kökünde PowerShell açıp `.\Quest-Kur.cmd --check` çalıştır. APK yolu ve ADB sürümü görünmeli. Bu kontrol cihaz bağlantısını sınamaz ve hiçbir uygulama yüklemez.

## 2. Quest'i bilgisayara bağla

1. Gözlüğü aç, kilidini kaldır. Eşlenmiş telefonda Meta Horizon uygulamasının gözlük simgesine dokun.
2. İlgili Quest'i seç. **Headset Settings → Developer Mode** yolundan geliştirici modunu aç. Seçenek görünmezse birinci bölümdeki hesap yetkilerini kontrol et.
3. USB ile bağlı başka Android telefon veya tabletleri ayır. Quest'i doğrudan bilgisayarın USB girişine bağla.
4. Gözlüğü tak. **Allow USB debugging?** sorusuna bu bilgisayarı tanıyorsan izin ver. Kalıcı izin yalnızca kendi güvendiğin bilgisayarın için uygun. Dosya erişimi bildirimi ayrı bir izindir.
5. İzin sorusu gelmezse gözlükte **Quick Controls → Settings → Developer → MTP Notification** seçeneğini kontrol et, ardından kabloyu çıkarıp yeniden tak. Menü adları işletim sistemi sürümüne göre farklı olabilir. [Meta cihaz kurulumu](https://developers.meta.com/vr/documentation/native/android/mobile-device-setup/)

### Kurulum yapmadan bağlantıyı sına

Proje klasöründe PowerShell açıp `.\Quest-Kur.cmd --device` çalıştır. Bu seçenek APK gerektirmez ve uygulama yüklemez. Araç USB bağlantısını, hata ayıklama iznini ve Quest modelini kontrol eder. Air Link oturumu tek başına bu kontrol için yeterli olmaz.

USB listesi boşsa Windows Aygıt Yöneticisi açıkken kabloyu çıkarıp yeniden tak. Listede yeni bir USB aygıtı görünmüyorsa önce başka bir veri kablosu ve doğrudan bilgisayardaki başka bir port dene. Quest görünüyorsa geliştirici modunu, gözlükteki hata ayıklama iznini ve Windows ADB sürücüsünü kontrol et. [Meta ADB kılavuzu](https://developers.meta.com/vr/documentation/native/android/ts-adb/)

## 3. Kurulum için bir yöntem seç

### A. Hazır Windows aracı

1. Dosya Gezgini'nde `D:\UnityHub\Projects\ChemLabVR1` klasörünü aç.
2. **Quest-Kur.cmd** dosyasına çift tıkla. Araç, aynı proje içindeki `Builds\Quest\ChemLabVR.apk` dosyasını bulur. Paketi gözlüğe dosya olarak kopyalaman gerekmez.
3. Bağlantı kurulamazsa ekrandaki öneriyi uygula. İlk soruda **E** yalnızca bağlantıyı yeniden tarar. Yetkilendirilmiş tek bir USB Quest algılanınca modeli kontrol et ve ayrı kurulum sorusunu oku.
4. **E** ile kurup aç, **A** ile yalnızca mevcut kurulumu aç veya **H** ile iptal et. `Success` yazıp oyun açılana kadar kabloyu çıkarma. Araç [ADB'nin güncelleme seçeneğini](https://developer.android.com/tools/adb) kullanır. Mevcut uygulamayı otomatik olarak kaldırmaz.
5. Güncelleme için ileride aynı aracı yeniden çalıştırabilirsin. Başka bir bilgisayarda Unity SDK yolu farklıysa B yöntemini kullan.

**İnternetsiz kullanım** için hazırlanmış klasörde `Quest-Rehber.html` dosyasını aç. Aynı klasördeki `Quest-Kur.cmd`, `Dosyalar` içindeki ADB ve APK'yı kullanır. Klasörün içeriğini bir arada tut. İlk kurulumda geliştirici hesabı ve gözlüğün hazırlanması internet gerektirebilir. USB üzerinden APK aktarımı yerel olarak gerçekleşir. Geliştirici modu açılamazsa galeriyi `Galeri/index.html` üzerinden gösterebilirsin.

### B. Meta'nın grafik arayüzü

[Meta Quest Developer Hub for Windows](https://developers.meta.com/vr/downloads/package/oculus-developer-hub-win/) uygulamasını kur ve yetkili hesapla giriş yap. **Device Manager** içinde bağlı gözlüğü seç. **Apps** bölümüne güncel APK'yı sürükle veya **Add Build** ile dosyayı seç. Kurulum tamamlanana kadar bekle. [Meta'nın APK yükleme rehberi](https://developers.meta.com/vr/documentation/unity/ts-mqdh-deploy-build/)

### C. PowerShell ile elle kurulum

Aşağıdaki ilk üç satır dosya yollarını belirler ve cihazları listeler. Bağlı Quest'in yanında `device` yazdığını kontrol et. Son komut kurulum yapar.

```powershell
$adb = 'D:\UnityHub\Editor\6000.6.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe'
$apk = 'D:\UnityHub\Projects\ChemLabVR1\Builds\Quest\ChemLabVR.apk'
& $adb devices -l
```

```powershell
& $adb -d install -r $apk
```

## 4. İlk açılış ve test

1. Oyun açıldıktan sonra kabloyu çıkarabilirsin. Elle açmak için sağ kontrolcüde Meta düğmesiyle sistem menüsünü aç.
2. **Library → Unknown Sources** bölümünde veya kütüphane filtresinde **ChemLabVR1** adını ara. [Meta'nın cihazda açma adımları](https://developers.meta.com/vr/documentation/unity/ts-mqdh-deploy-build/)
3. Yeni kontrolcü sürümünde sağ veya sol kontrolcüyü panele doğrult. İşaretçi sarıya dönünce aynı kontrolcünün işaret parmağı tetiğine bas. Her sahne açıldığında ileri bak. Panel bir kez hizalanır ve başını çevirdiğinde yerinde kalır. 1.3 (4) APK'sında eski başla işaretleme yöntemi geçerlidir.
4. **Deneyleri keşfet → Sodyum ve Su → Laboratuvara gir** yolunu izle. İki el veya kontrolcünün takibini ve masa yüksekliğini kontrol et.
5. **Dolabı aç** düğmesini seç. Sağdaki boş beheri sol taraftaki ışıklı tabana dik bırak. **Su doldur** düğmesini seç. Akış durduğunda su seviyesi yarıda olmalı.
6. Turkuaz saplı sanal maşayı önce hedef dışında bırak. Dolaba döndüğünü kontrol et. Yeniden kavra. Maşanın ucundaki küçük gümüş model hedefe geldiğinde halka yeşile döner. Tutuşu bırak ve su yüzeyini izle.
7. **Sonucu gör** düğmesini seç. **Tutuşmayı izle** olası bir sonucu ayrıca canlandırır. Ses düzeyini, iki gözde kıvılcımların görünürlüğünü ve sonuç metnini kontrol et. **Tekrar dene** ile dolap kapanmalı ve beher boşalmalı.
8. Deney seçimine ve ana menüye dön. **Çıkış** ile uygulamadan ayrıl. Ardından yeniden aç. Bulguları [TESTLER.md](TESTLER.md) dosyasına kaydet.

## 5. Sorun giderme

| Belirti | Yapılacak kontrol |
|---|---|
| Cihaz listesi boş | Gözlüğü uyandır, geliştirici modunu, veri kablosunu, USB portunu ve Windows ADB sürücüsünü kontrol et. |
| `unauthorized` | Gözlüğü takıp USB hata ayıklama isteğini onayla. Sonra kurulum aracını yeniden başlat. |
| `offline` | USB'yi yeniden tak, gerekirse gözlüğü yeniden başlat. |
| Birden fazla cihaz | Diğer Android cihazların USB kablolarını ayır. |
| `INSTALL_FAILED_UPDATE_INCOMPATIBLE` | Mevcut uygulama farklı imzayla kurulmuş olabilir. Aynı imzalı paketi kullan. Kaldırmak yerel verileri silebilir. Önce cihaz sahibine danış. |
| `INSTALL_FAILED_VERSION_DOWNGRADE` | Daha eski sürüm seçilmiş. `ChemLabVR.apk` dosyasını ve sürümünü kontrol et. |
| Uygulama görünmüyor | Doğru kullanıcı profilini ve Unknown Sources filtresini kontrol et. Bağlıyken PowerShell'de yukarıdaki `$adb` tanımından sonra `& $adb -d shell pm path com.chemlabvr.laboratory` komutu paket kuruluysa dosya yolu döndürür. |

## 6. Unity'den kendi APK'nı üretmek

Unity Hub'da bu proje için 6000.6.0f1 kullanılıyor. Gerekli modüller Android Build Support, Android SDK & NDK Tools ve OpenJDK. Bu bilgisayarda kurulu.

1. Projeyi aç ve sahnelerini kaydet. Play Mode'dan çık.
2. **File → Build Profiles** içinde Android'in etkin olduğunu doğrula. Gerekiyorsa Android profiline geç ve içe aktarımın bitmesini bekle.
3. Önceki çalışan APK'yı saklamak istiyorsan başka adla kopyala. Projede üst menüden **ChemLabVR → Build Quest Lab APK** komutunu seç.
4. Console'da başarı mesajını bekle. Komut `MainMenu → ScenarioSelection → Laboratory Scene` sahnelerini sırayla paketler. Dosya `Builds\Quest\ChemLabVR.apk` yoluna yazılır.
5. Kaynak kodu değiştirdiğinde daha önce kurduğun uygulama kendiliğinden güncellenmez. Yeni APK üret ve üçüncü bölümdeki kurulum yöntemlerinden birini tekrarla.
