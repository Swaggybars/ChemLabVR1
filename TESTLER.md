# ChemLabVR · Test ve kanıt çizelgesi

[Teslim planına dön](ROADMAP.md) · Deney tekrar sayıları hedeftir. Yalnızca gözlemlenen sonuçları kaydet.

## 13 Aralık 2026 · Laboratuvar ön kontrolü

| Ortam | Gözlem | Kapsam |
|---|---|---|
| Meta XR Simulator, geliştirici gözlemi | Masanın önünde başlıyor. Grab Interaction eklenmiş nesneler tutulabiliyor. Pembe yüzey görülmedi. | Temel erişim ve tutuş geçti. El ve kontrolcü ayrı ayrı ölçülmedi. |
| Unity Scene görünümü | Mavi küpe F ile odaklandıktan sonra yakın ve uzak görünümde masa ve küp görünür kaldı. | Yalnızca editör görünümü. Tekrarlarsa küçük bir nesneyi seçip fare Scene üzerindeyken F tuşuna bas. |
| Unity, düzeltme sonrası | 2.862 nesnede eksik MonoBehaviour sayısı 3’ten 0’a indi. 995 MeshRenderer için nesne adı, materyal adı, shader ve materyal yolu listesi aynı. | 36 FBX dosyasının içe aktarma ayarı güncellendi. 12 modelde materyaller açıkça eşleştirildi. |
| Quest 3 | Test bekliyor. | İlk APK editör düzeltmelerinden önce üretildi. |

**Sonraki cihaz testinde** — Simülatör kaydında OpenXR kumanda yakınlık profili, el takibi ve ses çıkışı mesajları da var. Kumandayla tutuşu, el takibini ve ses çıkışını ayrı doğrula. İki girişin aynı anda kullanılması teslim koşulu değil.

## 13 Aralık 2026 · Masa düzeni ve tutma testi

Yedi ana grubun altında 23 alt grup bulunuyor. `01 Deney Masası` içindeki `Kaplar`, `Tüpler ve Stand`, `Test Küpü` ve `Tezgâh` bölümleri çalışma alanını oluşturuyor. Kamerayı `02 VR ve Giriş > Meta XR` altında bulabilirsin.

| Kontrol | Sonuç |
|---|---|
| Kayıt ve yeniden yükleme | 348 kök nesne 7 ana gruba taşındı. Toplam 2.896 nesnede eksik script sayısı 0. Mevcut prefab bağlantıları korundu. |
| Yerleşim | Altı nesnenin başlangıç çarpışma sınırları masanın içinde. Birbirleriyle kesişmiyorlar. Tüpler, standla aynı yönde ve mesafede taşındı. |
| Meta XR bağlantıları | Sulu beher, boş beher, Erlenmeyer, iki tüp ve küpte el ve kontrolcü bileşenleri kendi Rigidbody ve Grabbable bileşenlerine bağlı. |
| Play Mode, otomatik | 6/6 geçti. Her Grabbable bileşenine sırayla kavrama, taşıma ve bırakma olayları gönderildi. Nesne başlangıç seviyesinin 66 cm altında tutulurken yerinde kaldı. Bırakıldığında ilk konumuna ve açısına döndü. |

Bu kontrol, fiziksel el veya kontrolcü algılama testi kapsamına girmez. Cihazda her nesneyi ayrı ayrı tut, masanın başka bir yerine bırak ve orada kaldığını doğrula. Ardından masadan düşür. `BenchItemReturn`, nesne ilk yüksekliğinin 45 cm altına indiğinde ve artık tutulmadığında başlangıç konumuna döndürür. İlk APK bu masa düzeninden önce üretildi.

## 13 Aralık 2026 · EXP001 akış testi

Unity düzenleme modunda `ChemLabVR > Tests > Check EXP001` komutu kayıtlı önizleme sahnesini ayrı açıp kapatır. Başarı mesajı `EXP001 flow checks passed.` şeklindedir.

- EXP001, sodyum, su ve önizleme bileşenlerinin bağlantıları doğrulandı. Laboratuvarda da deney yöneticisinin EXP001 verisine bağlı olduğu ayrıca kontrol edildi.
- Deneyi başlatmadan kavrama, erken bitirme, yanlış nesne, boş hedef, yanlış hedef ve çift bırakma akışı hatalı ilerletmedi. Kavrama sırasında sıfırlama geçti.
- İki ardışık turda her tur için tek tepkime isteği oluştu. Gözlemden sonra sonuca geçildi ve düğmeler başlangıç durumuna döndü.

Elle denemek için `Experiment_Na_Water` sahnesinde Play'e bas. Deneyi başlat, ardından kavra, bırak, sonucu gör ve sıfırla düğmelerini kullan. Düğmeler VR girdisini taklit eder. Bu testte görsel efekt, yazıların gözlükte okunabilirliği, gerçek kavrama ve hedef algılama ölçülmedi.

## 14 Aralık 2026 · Menüden laboratuvara

Geliştirici, altı nesneyi simülatörde tutabildiğini ve masaya rahat eriştiğini doğruladı. Düşürülen nesnelerin havada asılı kaldığını bildirdi. İlk otomatik test yalnızca fizik gövdesinin konumunu kontrol ettiği için bu sorun gözden kaçmıştı. Yeni testte sulu beherin fizik gövdesi geri dönerken görünür konumu ve altındaki hedefin masa dışında kaldığı gözlendi.

`BenchItemReturn` artık tezgâhın çarpışma sınırını kullanıyor. Merkez, tabla yüzeyinin 8 cm altına inince veya nesne 0,45 saniye boyunca masa dışında kalınca ilk pozuna dönüyor. Dönüş sırasında ara kareler için tutulan eski poz temizleniyor, fizik gövdesi ve görünür nesne birlikte güncelleniyor. Elde tutulan nesneye müdahale edilmiyor.

| Unity Play Mode + Meta XR Simulator | Sonuç |
|---|---|
| Ana menü | Kamera yönü ilk düğmeye çevrildi. Beklemeyle deney seçimi açıldı. Geri, yeniden giriş, laboratuvara geçiş ve seçim ekranına dönüş düğme olaylarıyla doğrulandı. |
| Masa | 6/6 geçti. Kavrama sırasında masa dışına taşıma, havada sabit bırakma, tabla üstünde tutma, seviye altı ve yerçekimiyle düşüş sınandı. Başlangıca dönüşte hem Rigidbody hem Transform için 1 cm tolerans kullanıldı. |
| EXP001 | İki otomatik tur geçti. Her turda yanlış bırakma reddedildi. Doğru bırakmada bir tepkime ve aktif kabarcık oluştu. Sonuç ve tekrar sonrasında simge başlangıca döndü. |
| Kapsam | Meta kavrama olayları kodla üretildi. Bu test, fiziksel kontrolcü, gerçek el takibi, gözlükte okunabilirlik veya kullanıcının elle tamamladığı deney turu olarak sayılmaz. |

**Tekrar çalıştırma** — Unity kapalıyken proje kökünde PowerShell ile aşağıdaki komutu kullan. Test kendisi Play Mode'dan çıkar. `-quit` eklemek testi yarıda bırakır. Grafik cihazı gerekli. Günlükte `LAB E2E RESULT 0` başarıyı gösterir. İlk denemelerde grafiksiz XR başlatma ve Play Mode içinden doğrudan uygulamayı kapatma sırasında çökme görüldü. Son koşuda Direct3D 11 ile önce Play Mode kapatıldı.

```powershell
& 'D:\UnityHub\Editor\6000.6.0f1\Editor\Unity.exe' -batchmode -force-d3d11 -projectPath "$PWD" -executeMethod BenchRun.Run -logFile "$PWD\Logs\BenchRun.log"
```

**Elle kontrol** — `MainMenu` sahnesinden Play'e bas. Baş yönünü düğmede 1,5 saniye tut veya kontrolcü tetiğini kullan. Deney seçimi üzerinden laboratuvara gir. Önce sulu beheri düşür, hedefin de beherle masaya döndüğünü doğrula. Deneyi başlat. Sanal Na simgesini önce hedef dışında, ardından turkuaz halkada bırak. Sonuç, tekrar deneme ve seçim ekranına dönüşü kontrol et.

## 14 Aralık 2026 · Laboratuvara geçişte donma

Kullanıcının paylaştığı dört hata, iki elin konumu ve dönüşüne yazılan geçersiz `NaN` değerleriydi. Unity günlüğünde her biri 999 kez tekrarlandı. Tamamı `OVRCameraRig.OnBeforeRenderCallback → UpdateAnchors` içinde oluştu. Laboratuvardaki `OVRManager.LateControllerUpdate` kapatıldı. Normal kare güncellemesi, baş takibi ve kavrama açık kaldı.

**Düzeltme sonrası** — Kullanıcının açık Unity editöründe Meta XR Simulator ile ana menüden başlayıp seçim, geri dönüş, laboratuvar, altı nesnenin düşüşü, iki tam EXP001 turu, seçim ve ana menüye dönüş sınandı. Testteki el etkileşimleri otomatik olaylarla üretildi. Sonuçta yeni `NaN` mesajı ve kırmızı hata sayısı sıfırdı. İki menüde `RotationOnly` doğrulandı. Çıkış düğmesinin olayı Play Mode'u sonlandırdı. Editörün Console panelinde 7 uyarı bulunuyordu.

**Cihazda kontrol** — Unity, Android için `Active Input Handling = Both` hakkında uyarı verdi. Bu sürümde mevcut giriş ayarı korundu. Fiziksel cihazda kumanda, el takibi, baş hareketleri ve uygulamadan çıkışı ayrı dene. [Kurulum ve sorun giderme](QUEST-KURULUM.md)

## 16 Aralık 2026 · EXP001 dolap ve yüzey tepkimesi

Unity 6000.6.0f1 Play Mode'da `BenchRun` ile ana menüden seçim ekranına, oradan laboratuvara ve tekrar seçime geçildi. İlk çalıştırmada etkin olmayan malzemelerin sıfırlanması hata verdi. Liste aktif malzemelerle sınırlandı. Son çalıştırmada iki tur tamamlandı, hata sayısı sıfırdı.

| Kontrol | Gözlem |
|---|---|
| Malzeme erişimi | İki etkin nesne var. Dolap kapalıyken ikisi de kilitli. Açıldıktan sonra beherin, dolum bitince maşanın el ve kontrolcü bileşenleri etkinleşti. |
| Düşüş ve yerleştirme | İki nesne düşme kontrolünü geçti. Hedef dışında bırakılan boş beher dolaba döndü. Tabana yerleştiğinde yeniden kavrama kilitlendi. Dolum sırasında akış ve kısmi doluluk, bitişte yarım kapasite doğrulandı. |
| Tepkime | Hatalı bırakmada maşa geri döndü. Geçerli bırakmada her turda tek tepkime, hareketli tanecik ve kabarcıklar gözlendi. Ayrı tutuşma kaydında ışık yandı ve tepkime sayısı değişmedi. |
| Panel ve tekrar | Sonuç metni taştı mı diye kontrol edildi. Açık kapağın düğmeyi kısmen kapattığı görüldü ve panel taşındı. Yeni konumdan düğme görünüyor. Yeniden başlatınca dolap kapandı, beher boşaldı. |

Kavrama olayları yazılımla üretildi. Gözlükte sağ bölmeye erişimi, maşanın ucunu hizalamayı, iki gözde efektleri, sesleri ve kare hızını ayrıca dene. [Güncel deneme sırası](QUEST-KURULUM.md#4-ilk-açılış-ve-test).

**Bilimsel kapsam** — [Royal Society of Chemistry](https://edu.rsc.org/experiments/reactivity-trends-of-the-alkali-metals/731.article) ve [Chemguide](https://www.chemguide.co.uk/inorganic/group1/reacth2o.html) temel alındı. Yaklaşık −184 kJ/mol değeri bir mol sodyum içindir. Animasyonun süresi, hareket ve tutuşma görsel anlatım amaçlıdır. Model sıcaklık veya basınç hesaplamaz. Ekrandaki adımlar yalnızca sanal istasyonda geçerlidir.

## 16 Aralık 2026 Çarşamba · İlk Quest 3 testi

**16 Aralık · Güncel cihaz adayı** — `Builds/Quest/ChemLabVR.apk`, 103.013.757 bayt, `com.chemlabvr.laboratory`, 1.3 (4), ARM64. Uygulama adı `ChemLabVR1`. APK v2 imzası, zipalign, baş ve isteğe bağlı el takibi bildirimleri ile `Quest-Kur.cmd --check` doğrulandı. Android için çift giriş sistemi uyarısı sürüyor. Fiziksel cihazda kontrolcü ve el takibini ayrı ayrı dene. Bu bilgisayardaki Unity görüntüleri ve test günlüğü `Builds/Quest/Onizleme-1.3/` klasöründe.

SHA-256 `812B3518455D36EA107D37F1BCE3D9E6B1DEF279D52AB390784F089F39037836`

**14 Aralık · Önceki sürüm** — `Builds/Quest/ChemLabVR-1.2.apk`, 102.888.689 bayt, `com.chemlabvr.laboratory`, 1.2 (3), ARM64. APK v2 imzası ve zipalign geçti. Paket içindeki sahne sırası `MainMenu → ScenarioSelection → Laboratory Scene`. Uygulama adı `ChemLabVR1`. VR baş takibi ve isteğe bağlı el takibi manifestte doğrulandı.

SHA-256 `F15E148082FA01C7CDB68E7807EEB11197DDD5952CDD59863A06AA3989E7478D`

**Önceki sürüm** — `Builds/Quest/ChemLabVR-1.1.apk`, 103.362.801 bayt, 1.1 (2). Menü ve el takibi düzeltmelerinden önceki yedek.

SHA-256 `ADE418322E888FAFC4A3736D5D60FADEE795666F3F2FE3FDEB474AA06F5D2FA9`

**Ön hazırlık** — APK'yı önceden üret. Sürüm adını ve kaynak kaydını eşleştir. Bekleyen değişiklik varsa belirt. Veri kablosu, şarj, cihaz erişimi ve yükleme yetkisini kontrol et. İkinci oturumda önceki çalışan APK da yanında olsun. Erişim süresini ilk derlemenin bitmesini bekleyerek harcama.

**13 Aralık · Laboratuvar APK’sı hazır** — `Builds/Quest/ChemLabVR-Lab.apk`, 101.268.825 bayt. Paket `com.chemlabvr.laboratory`, sürüm 1.0 (1), ARM64. Unity derlemesi, APK v2 imzası ve zipalign kontrolü başarılı. Quest 3, VR ve isteğe bağlı el takibi manifestte yer alıyor. Deney ve menüler bu pakette yok. Cihaz davranışı henüz doğrulanmadı.

SHA-256 `C79AD0310057FDB761F6E3EE34B747A82C938D9F844198A6691A6DDFF8FBEBAC`

Kaynak tabanı `414c444` ve yerel değişiklikler. Masa önündeki kamera başlangıcı `(-1.68, 0.0666, 6.04)`. 15 Aralık’ta yeni APK üretilirse aynı dosya adı kullanılsa bile özet değerini yeniden hesapla.

| Öncelik | A · 16 Aralık | B · 26 Aralık önerisi, henüz kesinleşmedi |
|---|---|---|
| İlk 5 dk | Kurulum ve PC bağlantısı olmadan açılış. Laboratuvar iki gözde de görünüyor mu? | Sürüm kimliğini doğrula. Uygulamayı kapatıp yeniden aç. |
| 5–15 dk | Masaya erişim, yazılar ve sanal kavrama. Kontrolcüyle beş tekrar, vakit varsa el takibiyle aynı kontrol. | EXP001, EXP002 ve EXP003 için birer tam tur. Önce tamamlananları kaydet. |
| 15–30 dk | Uygulamayı tamamen kapatıp gözlükten yeniden aç. Masa hizasını ve tekrar kavramayı kontrol et. İlk sorunu kaydet. | Her senaryoda üç tam tura ulaş. Sıralamayı değiştir. Deney ortasında sıfırla, seçim paneline dön. |
| Ek zaman | İlk engelin görüntüsünü veya hata kaydını al. Düzeltme varsa aynı testi yinele. | Sonuç ekranları, ek kısa kayıt, görsel kararlılık ve düzeltilen hataların tekrarı. |

### Oturum A · Cihaz kaydı

| APK sürümü | Bağımsız açılış ve tekrar | İki gözde görüntü ve masa hizası | Kontrolcü başarılı / 5 | El takibi başarılı / 5 | İlk hata veya kayıt |
|---|---|---|---|---|---|
| 1.3 (4) · 812B3518 | Bekliyor | — | — | — | — |
| 1.2 (3) · F15E1480 | Yedek | — | — | — | — |

## 17 Aralık 2026 · Kontrolcü ve yön hizalama

Kullanıcı önceki sürümde Air Link ile donma sorununun düzeldiğini bildirdi. Yeni kontroller Unity kaynak kodunda. 1.3 (4) APK'sı değişmedi.

İzole Unity testinde ana menü ve seçim sahneleri −105°, 36° ve 153° başlangıç yönlerinde 1,65 m ileride hizalandı. İki sanal Input System kontrolcüsüyle ayrı ayrı tetikleme, basılı tutma ve hedef dışına basma sınandı. Laboratuvarı temsil eden test düzeneğinde yatay konum ve yön düzeldi, göz yüksekliği korundu. Bu testte gerçek Meta takibi kullanılmadı.

Air Link kontrolünde düğmeye yalnızca bakarak bekle. Ekran değişmemeli. Soldan ve sağdan ayrı ayrı seçim yap. Geçişte tetiği bırakmadan bekle ve ikinci bir işlem olmadığını doğrula. Laboratuvarda masanın karşıda, rehberin görünür ve dolabın erişilebilir olduğunu kontrol et.

## 19 Aralık 2026 · Ortak dolap ve rehber

Unity 6000.6.0f1 ile `ExperimentFlowCheck` ve `BenchRun.Run` çalıştı. Grafik olmadan ilk çalıştırma OpenXR eklentisi kapanırken çöktü. Grafik açık, XR başlatması yalnızca toplu testte devre dışı ve giriş olayları yazılımla üretilmiş durumda iki tur geçti. Son günlük `Library/CommonBench4.log` içinde `LAB E2E RESULT 0` görüldü. İsteğe bağlı `-benchShots` parametresi ekran görüntülerini Library altına yazar. Bu test gerçek kontrolcü ve gözlük doğrulamasını kapsamaz.

| Kontrol | Sonuç |
|---|---|
| Gözlük, önlük, eldiven | İki kez aynı seçimi yapmak eksik ekipmanın yerini almadı. Üç seçim tamamlanınca Devam açıldı. |
| Tahmin ve değerlendirme | Bir tur yanlış, diğer tur doğru seçimler denendi. Yanlış tahmin uygulamayı engellemedi. İki yanıtın açıklaması ve sonuç ekranı kontrol edildi. |
| Ortak dolap | Üç raf gezildi. Erlen yanlış seçimde geri döndü. Taban dışındaki beher rafa döndü. Yerleştirilen beher raf değiştirirken istasyonda kaldı. |
| Sonuç ve sıfırlama | İki turda birer tepkime gerçekleşti. Tutuşma canlandırması sayacı değiştirmedi. Üçüncü turda hazırlık sırasında sıfırlama dolabı kapattı, ilk rafı açılışa hazırladı ve önceki seçimleri temizledi. |

**Air Link denemesi** — MainMenu üzerinden laboratuvara gir. Üç ekipmanı seç ve tahmin yap. İlk raftan önce erleni, ardından beheri dene. Doldur düğmesinden sonra Diğer raf ile ikinci rafa geç ve maşayı kavra. Değerlendirme, geri bildirim ve yeniden başlatmayı kontrol et. Bu sürüm için APK üretilmedi.

## 20 Aralık 2026 · EXP002 ve ortak güvenlik akışı

`MainMenu` → Deneyleri keşfet → ikinci deney **Asit ve Baz** → laboratuvar. İki deney aynı sahneyi kullanır. EXP002 içinde ikinci raftaki alet yuvası mavi NaOH kartuşuna ayrılır.

| Unity Play Mode kontrolü | Beklenen davranış |
|---|---|
| Depolama | İki deneyde de ayrı depolama uyarısı görünür. Matris ile işaretlerin iki sayfasına bakıp özete dönülebilir. |
| Giyinme | Gözlüğü yüzün önüne, önlüğü göğse, eldivenleri ilgili bileğe yaklaştırıp bırak. Yanlış yere bırakılan parça geri döner. Dört parça takılmadan tahmine geçilmez. |
| Dolap | Erlen yerine boş beheri seç. Işıklı tabana yerleştirip doldur. İkinci raftan kartuşu al. Beyaz ucunu hedef halkası yeşile dönünce bırak. |
| Gözlem | Paneldeki **Doz ver** ile ilerle. Her adım kendi kendine durur. İndikatörün ve iki göstergenin değişimini karşılaştır. Beşinci dozdan sonra **Baz fazlası** ile son gözlemi yap. |
| Yeniden başlatma | Son soruyu yanıtla. Geri bildirim ve sonucu gör. Tekrar denediğinde kap boş, sayaçlar sıfır ve ekipmanlar çıkarılmış olmalı. |

### Ölçüm modelini yorumlama

İki sanal çözelti de 1 M kabul edilir. `NeutralisationEffect.Calculate` kuvvetli asit ve baz için yük denkliğini ve 25 °C referansında suyun iyon çarpımını kullanır. Sıcaklık hesabında 1 L çözelti için 4180 J/K ısı kapasitesi ve oluşan su başına yaklaşık −57 kJ/mol nötrleşme entalpisi varsayılır. Ortama ve behere ısı aktarımı, seyreltme ısısı, iyon etkinliği ve sıcaklığın pH üzerindeki etkisi hesaba katılmaz. [Scranton Üniversitesi, Heat of Neutralization](https://www.scranton.edu/faculty/baumann/courses/labs/360_2.pdf)

| Model noktası | Hacim | pH | Sıcaklık | Sanal evrensel indikatör |
|---|---:|---:|---:|---|
| Başlangıç | 150 mL | 0,00 | 25,0 °C | Kırmızı |
| Eşdeğerlik | 300 mL | 7,00 | 31,8 °C | Yeşil |
| Baz fazlası | 307,5 mL | 12,39 | 31,7 °C | Mor |

Değerler simülasyon çıktısıdır. Renk, sanal indikatörü temsil eder. Çözeltilerin kendine özgü rengi olarak yorumlanmamalıdır.

### Depolama ve kaynaklar

`StorageGuide`, gönderilen matrisin dokuz tehlike grubunu karşılaştırır. Birden fazla işaret varsa en kısıtlayıcı sonuç kullanılır. Bir grubun eksik olması uygunluk anlamına gelmez. Kimyasala özgü uyumsuzluk genel tablodan önce gelir. Kullanılan sınıflandırmalar bu deneydeki sanal derişimler içindir. Gerçek depolama kararı için ilgili ürüne ait güncel güvenlik bilgi formu gerekir.

- [Maryland Üniversitesi, kimyasalların ayrılması](https://www.umaryland.edu/ehs/research-safety/lab-auditing/additional-information-on-audit-findings/chemical-segregation-tip-sheet/)
- [1 M HCl](https://www.sigmaaldrich.com/US/en/sds/mm/1.09057?userType=anonymous), [1 M NaOH](https://www.sigmaaldrich.com/US/en/sds/mm/1.09137?userType=anonymous) ve [sodyum](https://www.sigmaaldrich.com/sds/aldrich/262714) güvenlik bilgi formları
- [Görsel ve model kaynakları](Assets/_Project/Resources/LabKit/Sources.txt)

### Doğrulama kapsamı

Unity 6000.6.0f1 üzerinden `BenchRun.Run` komutu, XR başlatması kapalıyken Meta kavrama olaylarını ve kontrolcü seçimlerini yazılımla üretir. EXP002 bir tur, EXP001 iki tur çalıştırılır. Gerçek gözlükte ve Air Link üzerinden bu sürüm için kontrol bekleniyor. Özellikle raf erişimini, eldivenlerin bileğe oturmasını, el takibinden kontrolcüye geçişi, renkleri ve iki gözde yazı okunabilirliğini kontrol et. APK üretilmedi.

## 20 Aralık 2026 · EXP003 Hidrojen peroksitin parçalanması

Unity Play Mode testinde kontrol beheri hedef kabul edilmedi. Duraklatma sırasında sıcaklık göstergesi, oksijen yüzdesi ve kabarcıklar sabit kaldı. Gözlem sonunda model sağ beher için %92,55 ve 53,1 °C, kontrol için yaklaşık %0 ve 25,0 °C gösterdi. Yeniden oynatma ikinci bir deney sonucu üretmedi. Bu kontroller yazılımla oluşturulan Meta olaylarıyla yapıldı. Fiziksel kontrolcü, gerçek el takibi, stereo görünüm ve ses düzeyi gözlükte ayrıca kontrol edilecek.

**Air Link kontrolü** — Deney seçim ekranından Hidrojen Peroksit'i aç. Güvenlik özetini incele, ekipmanları tak ve tahminini seç. Boş beheri ışıklı tabana oturtup dolumu başlat. Solda eş kontrol örneği belirmeli. İkinci raftan sarı spatülü tut. Ucunu önce kontrol beherine yaklaştır. Hedef onayı yalnızca sağdaki deney beherinde görünmeli. Halkada bıraktıktan sonra tanelerin düşüşünü, kabarcıkların kaynağını ve iki beherdeki farkı izle. **Duraklat** ile anı dondur. Sıcaklık, oksijen yüzdesi ve kabarcıklar sabit kalmalı. **Sürdür** ile devam et. Sonuç ekranından yeniden izle ve baştan başlat.

| Beklenen gözlem | Modelin yorumu |
|---|---|
| Solda 25 °C civarında kalan, görünür kabarcığı olmayan kontrol | Aynı başlangıç miktarında, katalizörsüz ayrışma bu kısa gözlem aralığında çok yavaştır. |
| Sağda siyah MnO₂ taneleri ve O₂ kabarcıkları | Katı katalizörün yüzeyinde gaz çıkışı belirginleşir. Taneler dipte kalır. |
| O₂ yüzdesi artarken gaz çıkışının yavaşlaması | Yüzde, tam ayrışmada oluşabilecek toplam oksijenin o ana kadar oluşan payıdır. Kabarcık sayısı gaz miktarını ölçmez. |
| Sıcaklık artışı | Ayrışma ekzotermiktir. Isı üretimi azaldığında çevreye kayıp baskın hâle gelebilir. |

**Model sınırları** — 2 H₂O₂ → 2 H₂O + O₂. İki örnekte de sanal %6 çözelti ve 25 °C başlangıç kabul edilir. `PeroxideEffect.Model` birinci dereceden iki örnek hız eğrisi kullanır. Hız ve ısı kaybı katsayıları sınıf içi görselleştirme için seçildi. Yaklaşık 98 kJ/mol ısı açığa çıktığı, çözeltinin suya yakın ısı kapasitesine sahip olduğu ve ortamla ısı alışverişinin sıcaklık farkıyla orantılı olduğu varsayılır. Denklemdeki katsayılar gereği katalizör tam ayrışmada elde edilebilecek O₂ miktarını değiştirmez. Ekran süresi ve sayılar deneysel veri olarak kullanılamaz.

**Kaynaklar** — [Washington Üniversitesi gösterimi](https://chem.washington.edu/lecture-demos/decomposition-h2o2-mno2), [Utah State Üniversitesi enerji bilgisi](https://mae-nas.eng.usu.edu/Peroxide_Web_Page/chapter_1.html), [%6 çözelti güvenlik bilgi formu](https://sds.aquaphoenixsci.com/SDS/Hydrogen%20Peroxide%206%20Solution%20Stabilized%20%28S25361%29_GHSUnitedStatesSDS_en_2020-08-11.pdf), [MnO₂ ürün bilgisi](https://www.sigmaaldrich.com/US/en/product/aldrich/529664), [oksijenin yanmaya etkisi](https://www.linde-gas.com/products-and-services/gases/oxygen), [USC kimyasal güvenlik rehberi](https://ehs.usc.edu/research/lab/time-sensitive-chemicals/other-time-sensitive-chemicals/).

Oksitleyici simgesi açığa çıkan oksijeni ifade eder. Depolama matrisinin girdileri yalnız başlangıç maddeleridir. Katalizörün peroksitle teması ayrışmayı hızlandırdığı için genel matris sonucunun önüne ayrı depolama uyarısı geçer.

## 20 Aralık 2026 · EXP004–008 ve sekiz senaryonun ortak testi

**Son çalıştırma geçti.** `Library/CommonBench13.log` içinde EXP001–008 için ayrı ayrı `PASS` ve test sonunda `LAB E2E RESULT 0` kaydedildi. Yeni deneylerde sıcaklık düşüşü, çeker ocak ve gaz, kararma ve büyüme, üç basınç durumu ve uzaktan izleme ekranı kontrol edildi. Bu sonuç fiziksel VR donanımında alınmadı.

Unity 6000.6.0f1 Play Mode içinde `BenchRun.Run` ana menüden başlayarak her deneyi seçer. İsteğe bağlı `-benchFast` yalnızca otomatik testte oyun saatini iki kat hızlandırır. `-benchShots` ekran görüntülerini Library klasörüne yazar. Test, ekipman ve nesne kavrama olaylarını yazılımla oluşturur. Her senaryoda kimlik aktarımını, tahmin ve değerlendirmeyi, hatalı bırakmayı, doğru hedefi, sonuç ekranını ve sıfırlamayı kontrol eder. Yeni deneylerde tekrar oynatma aynı oturumda ikinci bir sonuç oluşturmamalı.

| Deney | Model neyi gösteriyor? | Gözlükte kontrol |
|---|---|---|
| EXP004 | Isı alan kuru buz küçülür. Görünür sis, soğuyan havada yoğunlaşan su damlacıklarını temsil eder. Sıcaklık değişimi yaklaşık bir enerji bilançosuna dayanır. | Maşanın ucundaki örneği ve beyaz sisi ayırt et. Sis taşarken su sıcaklığı okunmalı. |
| EXP005 | Kapalı sanal çeker ocakta bakır azalır, çözeltinin rengi değişir. Gazın yayılması ve emişi nitel olarak canlandırılır. | Cu kumandasını kabinin üstündeki hedefe götür. İki göstergeyi ve gazı birlikte görebilmelisin. |
| EXP006 | Kararma ve gözenekli sütunun büyümesi ayrı aşamalardır. Denklem su kaybını sadeleştirir. Gerçek kalıntı saf karbon değildir. | Kumandayı kullanırken kabin ve hedef birbirini örtmemeli. Sonuçtaki sakkaroz formülünü oku. |
| EXP007 | Açık sistem, esnek balon ve sabit hacim aynı sanal gaz üretimiyle karşılaştırılır. Modelde sıcaklık sabit, basınç ve hacimler başlangıç değerlerine göre bağıl alınır. | Balonu gör ve Sabit hacim ile ilerle. İbreyle sayısal değeri karşılaştır. Tekrar oynatmada üç aşama otomatik ilerlemeli. |
| EXP008 | Öğrenci yalnız izleme modülü ve kumanda kullanır. Parlaklık sınırlandırılır. Işık ve soğuma farklı sürelerde gösterilir. | Başını çevirmeden paneldeki görüntü, metin ve ısı çubuğu birlikte görülebilmeli. Tekrardan sonra panel eski düzenine dönmeli. |

EXP007'de başlangıç basıncı 1,00 kabul edilir. Açık sistemde ortam basıncı korunur. Esnek sistemde temsili son oran 1,04'tür. Sabit hacim modelinde 1,55'tir. Bunlar sınıf içi karşılaştırma için seçilmiş boyutsuz değerlerdir. Gerçek kap dayanımı, balon esnekliği veya güvenli çalışma basıncı hesaplanmaz. EXP005, EXP006 ve EXP008'de gerçek kimyasal işlemin yerini kapalı sanal gösterim alır.

### Bilimsel dayanaklar

- EXP004 için [Rutgers sis açıklaması](https://chem.rutgers.edu/cldf-demos/1029-cldf-demo-fog-formation), [NIST faz verileri](https://webbook.nist.gov/cgi/cbook.cgi?ID=C124389&Mask=8004) ve [ECU güvenlik rehberi](https://oehs.ecu.edu/chemical-hygiene/lab-safety/lab-safety-resource-index/dry-ice/)
- EXP005 için [Wisconsin Üniversitesi](https://www2.chem.wisc.edu/deptfiles/genchem/demonstrations/Gen_Chem_Pages/04chemrxnpage/nitric_acid_acts_on_copper.htm) ve [NIOSH azot dioksit bilgisi](https://www.cdc.gov/niosh/npg/npgd0454.html)
- EXP006 için [Illinois Üniversitesi](https://www.chemdemoroom.web.illinois.edu/demos/dehydration-of-sucrose.pdf)
- EXP007 için [American Chemical Society](https://pubs.acs.org/doi/10.1021/ed074p1328A) ve [Penn State gaz yasaları](https://courses.ems.psu.edu/meteo300/node/644)
- EXP008 için [Stanford Üniversitesi gözlem görseli](https://chemistry.stanford.edu/news/chemistry-pictures-unleashing-power-thermite)

Otomatik testten ayrı olarak Air Link ve Quest 3 denemeleri bekliyor. Ses seviyeleri, iki gözde efektler, gerçek el takibi, kontrolcü erişimi ve cihaz performansı gözlükte doğrulanacak. Bu çalışma sırasında APK üretilmedi.

## Kabul kontrolü

Her aday sürümde simülatör ve gerçek cihaz için ayrı satır aç. Bir testin geçmediği noktada hata ve tekrar adımlarını yaz. Temel cihaz testinden geçen ama deney içermeyen APK, senaryo doğrulaması sayılmaz.

| Kod | Deneme | Geçme ölçütü |
|---|---|---|
| T01 | Soğuk açılış | APK bağımsız açılır. Tek kamera düzeni, doğru masa ve kullanılabilir giriş vardır. |
| T02 | İçeriği oku | Teori, kimyasal kartları ve sanal güvenlik uyarısı erişilebilir. Türkçe harfler, H₂O ve → doğru görünür. |
| T03 | Yönerge ve kavrama | Her zaman tek aktif yönerge görünür. Doğru nesne kavranır ve bırakılabilir. |
| T04 | Hedefi ıskala veya nesneyi düşür | Sonuç açılmaz. Nesne yine erişilebilir olur. Yeniden başlatmak için bilgisayar gerekmez. |
| T05 | Geçerli sanal bırakma ve tekrar temas | Her turda yalnızca bir gözlem ve doğru senaryonun tek sonucu açılır. Erken veya çift tetikleme yoktur. |
| T06 | Doluluk ve sonuç | Başlangıç doluluğu, etki, denklem ve sonuç seçili veriyle uyuşur. Açıkta test düğmesi yoktur. |
| T07 | Ortada ve bitişte sıfırla | Nesneler, kap, adımlar ve efektler başlangıca döner. Önceki etkiler gecikmeli olarak yeniden belirmez. |
| T08 | Deney değiştir | Çoklu sürümde 1 → 2 → 3 → 1 sırası çalışır. Önceki kart, nesne veya olay taşınmaz. Tekli sürümde uygulanmaz. |
| T09 | Ek deney maliyeti | Eklenen veri dosyaları, yeni sahne ve C# değişiklikleri sayılır. Ortak yapı için hedef yeni sahne ve yeni sınıf sayısının sıfır olmasıdır. |

**Önerilen teslim eşiği** — Her sunulan deney aynı son APK'da art arda üç kez tamamlanıp sıfırlanabilsin. Hatalı tetikleme, takılı kalan adım ve çökme sıfır olsun. Bir sürüm değişirse yeni satır ekle. Önceki başarısız turu silme. Üç tekrar geliştirici kontrolüdür, istatistiksel etkililik kanıtı sağlamaz.

## Kayıt

Başarılı tur oranı = tamamlanıp sıfırlanan tur / başlatılan geçerli tur. Bilinmeyen ölçümü boş bırak. Kasıtlı ıskalama testini ayrı kaydet. Test tarihini, girişi ve cihazı değiştirince yeni satır ekle. Ekran görüntülerinde kişisel bilgileri paylaşma.

| Tarih · sürüm | Ortam · giriş | Senaryo | Başarılı / toplam | Erken veya çift tetikleme | Sıfırlama hatası | Geçmeyen kodlar · kanıt |
|---|---|---|---|---|---|---|
| — | Simülatör | EXP001 | — | — | — | Bekliyor |
| — | Simülatör | EXP002 | — | — | — | Bekliyor |
| — | Simülatör | EXP003 | — | — | — | Bekliyor |
| — | Simülatör | EXP004 | — | — | — | Bekliyor |
| — | Simülatör | EXP005 | — | — | — | Bekliyor |
| — | Simülatör | EXP006 | — | — | — | Bekliyor |
| — | Simülatör | EXP007 | — | — | — | Bekliyor |
| — | Simülatör | EXP008 | — | — | — | Bekliyor |
| — | Quest 3 | EXP001 | — | — | — | Bekliyor |
| — | Quest 3 | EXP002 | — | — | — | Bekliyor |
| — | Quest 3 | EXP003 | — | — | — | Bekliyor |
| — | Quest 3 | EXP004 | — | — | — | Bekliyor |
| — | Quest 3 | EXP005 | — | — | — | Bekliyor |
| — | Quest 3 | EXP006 | — | — | — | Bekliyor |
| — | Quest 3 | EXP007 | — | — | — | Bekliyor |
| — | Quest 3 | EXP008 | — | — | — | Bekliyor |

| Deney | Eklenen veriler | Yeni sahne | Yeni sınıf | Değişen mevcut kod | Süre ve gerekçe |
|---|---|---|---|---|---|
| EXP002 | HCl, NaOH, nötrleşme | Hayır | NeutralisationEffect, LabMeasurements, WearableKit, SafetyBoard, LabProps | Rehber, dolap bağlantısı, çözelti hacmi, tehlike sınıfları | Süre ölçülmedi. Ortak güvenlik ve ölçüm eklendi. |
| EXP003 | H₂O₂, MnO₂, parçalanma | Hayır | PeroxideEffect, OxygenBubbles | Deney seçimi, ölçüm, dolum, gözlem ve güvenlik | Süre ölçülmedi. İki beher, kabarcıklar ve duraklatma eklendi. |
| EXP004 | Kuru buz | Hayır | DryIceEffect | Ortak gösterge ve sis | Süre ölçülmedi. |
| EXP005 | Bakır, nitrik asit | Hayır | CopperEffect | Kapalı gösterim, çeker ocak | Süre ölçülmedi. |
| EXP006 | Sakkaroz, sülfürik asit | Hayır | SugarEffect | Kapalı gösterim, gözenekli yüzey | Süre ölçülmedi. |
| EXP007 | Sirke, sodyum bikarbonat | Hayır | PressureEffect | Üç model, ortak gösterge | Süre ölçülmedi. |
| EXP008 | Sanal kumanda ve izleme modülü | Hayır | ThermiteEffect | Uzaktan izleme paneli | Süre ölçülmedi. |

## Aksaklık kararları

- **APK üretilemiyor** — İlk gerçek derleme hatasını ve sürüm bilgisini kaydet. Son özet mesajıyla yetinme. Sonraki oturumda önce bu hatayı çöz. Aynı anda paket güncelleme ve sahne değişikliği yapma.
- **Menü gözlükte çalışmıyor** — Doğrudan EXP001 ile aç. Bilgi kartını, yönergeyi, sonuç ve tekrar kontrolünü masa üzerinde tut. Menü düzelene kadar diğer deneyleri cihazda doğrulanmış sayma.
- **El takibi kararsız** — Kontrolcüyle yakın kavramaya geç. Kontrolcü sorunlu, el takibi güvenilir ise tersini uygula. Seçilen yöntemle baştan sona yeniden dene.
- **Gözlük günü iptal** — Aynı sürümün simülatör testleri ve ekran kaydı alınır. Cihaz testi ilk uygun erişime taşınır. Hiç erişim olmazsa bağımsız cihaz uyumluluğunu doğrulanmamış olarak raporla.
- **Son APK bozuk** — Test edilmiş sürüme dön. Yeni kayıtta farklı APK'dan alınan sonuçları birleştirme. Kaynak sürümü ile teslimdeki özelliklerin eşleştiğini kontrol et.
