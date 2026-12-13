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

## 16 Aralık 2026 Çarşamba · İlk Quest 3 testi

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
| 1.0 (1) · C79AD031 | Bekliyor | — | — | — | — |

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
| — | Quest 3 | EXP001 | — | — | — | Bekliyor |
| — | Quest 3 | EXP002 | — | — | — | Bekliyor |
| — | Quest 3 | EXP003 | — | — | — | Bekliyor |

| Deney | Eklenen veriler | Yeni sahne | Yeni sınıf | Değişen mevcut kod | Süre ve gerekçe |
|---|---|---|---|---|---|
| EXP002 | — | — | — | — | — |
| EXP003 | — | — | — | — | — |

## Aksaklık kararları

- **APK üretilemiyor** — İlk gerçek derleme hatasını ve sürüm bilgisini kaydet. Son özet mesajıyla yetinme. Sonraki oturumda önce bu hatayı çöz. Aynı anda paket güncelleme ve sahne değişikliği yapma.
- **Menü gözlükte çalışmıyor** — Doğrudan EXP001 ile aç. Bilgi kartını, yönergeyi, sonuç ve tekrar kontrolünü masa üzerinde tut. Menü düzelene kadar diğer deneyleri cihazda doğrulanmış sayma.
- **El takibi kararsız** — Kontrolcüyle yakın kavramaya geç. Kontrolcü sorunlu, el takibi güvenilir ise tersini uygula. Seçilen yöntemle baştan sona yeniden dene.
- **Gözlük günü iptal** — Aynı sürümün simülatör testleri ve ekran kaydı alınır. Cihaz testi ilk uygun erişime taşınır. Hiç erişim olmazsa bağımsız cihaz uyumluluğunu doğrulanmamış olarak raporla.
- **Son APK bozuk** — Test edilmiş sürüme dön. Yeni kayıtta farklı APK'dan alınan sonuçları birleştirme. Kaynak sürümü ile teslimdeki özelliklerin eşleştiğini kontrol et.
