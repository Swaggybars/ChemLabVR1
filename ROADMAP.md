# ChemLabVR · 1 Ocak 2027 teslim planı

**Hedef** — Lise öğrencisi sanal laboratuvarda üç rehberli kimya deneyinden birini seçer, bir nesneyi kavrayıp hedefe bırakır, gözlemi denklemle ilişkilendirir ve deneyi yardımsız tekrarlayabilir.

**Durum · 16 Aralık 2026** — EXP001'de dolap, boş beher, su dolumu ve sanal maşa kullanılabiliyor. İki tam tur Unity'de sınandı. Fiziksel Quest 3 testi bekliyor. [Test ve kanıt çizelgesi](TESTLER.md).

## Teslim kararları

| Kapsam | Ne zaman seçilir? | Tamamlanmış ürün |
|---|---|---|
| Acil sürüm | 20 Aralık sonunda EXP001 tamamlanmadıysa tüm geliştirme zamanı ilk deneye ayrılır. | Doğrudan deney masasında açılan tek senaryo. Altı eğitim öğesi, etkileşim, gözlem, sonuç ve yeniden başlatma. |
| Ana hedef | EXP001 oynanabiliyor ve yeniden başlatılabiliyorsa | Ortak laboratuvarda seçim paneli ve üç tamamlanmış senaryo. Her birinin ayrı içeriği, sonucu ve test kaydı var. |
| 4–5 deney | İlk üçü, rapor taslağı ve cihaz testi önden bittiyse, 27 Aralık öncesinde ek zaman varsa | Yalnızca aynı bileşenlerle kurulabilen, kaynakları kontrol edilmiş ve cihazda denenmiş ek senaryolar. |

**27 Aralık akşamı kapsamı kapat.** İki deney geçtiyse ikisini de koru. Tamamlanmayan kartları gizle. O tarihten sonra yalnızca hata düzeltme, doğrulama, kayıt ve rapor var. Çalışan son sürümü, ona karşılık gelen kaynak sürümünü ve kanıtları birlikte sakla.

## 1. Başlangıç noktası ve temizlik

- [x] Aktif kök dıştaki `ChemLabVR1`. Unity Hub'da yanında `Assets/_Project`, `Packages` ve `ProjectSettings` bulunan klasörü aç. Unity sürümü `6000.6.0f1`.
- [x] İçteki `ChemLabVR1/` aynı uzak depoya bağlı. İçteki `f4f9347`, dıştaki `414c444` kaydının üç adım gerisinde. İç klasör kök Git takibinden dışlandı, yerinde duruyor. İleride arşivlenecekse önce izlenmeyen ve yok sayılan yerel dosyaları ayrıca kontrol et.
- [x] Geliştirme sahnesi `TestScene` genel derleme listesinden devre dışı bırakıldı. Dosyası korunuyor. Proje kodundaki yüklemeler sahne adına göre yapılıyor.
- [x] 13 Aralık simülatör oturumunda 5 Aralık tarihli UI önizleme hatası tekrarlanmadı. C# derlemesi başarılı.
- [ ] Yerel `LiberationSans SDF - Fallback.asset` değişikliğini ayrı incele. Türkçe karakterler, alt indisler ve ok işareti için gözlükte metin testi yap.
- [x] İlk Android derlemesi tamamlandı. Paket kimliği `com.chemlabvr.laboratory`. Android hedefi seçiliyken `ChemLabVR/Build Quest Lab APK` artık menülerle birlikte üç sahneyi `Builds/Quest/ChemLabVR.apk` olarak paketler. Eski `ChemLabVR-Lab.apk` korunur.
- [x] Eski kamera düzenindeki `DollyTrack1`, `CM vcam1` ve `cm` nesnelerinin eksik script kayıtları temizlendi. XR kamerası korundu.
- [x] Laboratuvar yedi ana grupta düzenlendi. Deney masasındaki altı nesnenin tutma bağlantıları ve düştükten sonra masaya dönmesi Play Mode’da kontrol edildi.
- [x] EXP001 içeriği `ExperimentData` üzerinde tanımlandı. `ExperimentManager` tanıtım, kavrama, bırakma, gözlem ve sonucu yönetiyor. Laboratuvarda `01 Deney Masası` üzerinde EXP001 atanmış durumda.
- [x] Sanal Na simgesi, sulu beherde hedef algılama, Meta kavrama ve bırakma olayları, VR yönergeleri, kabarcık efekti ve fiziksel sıfırlama eklendi.
- [x] 14 Aralık'ta menüler, yeni masa ve EXP001 içeren 1.1 (2) APK üretildi. Paket, imza, hizalama ve üç sahnenin sırası doğrulandı.
- [x] 14 Aralık'ta laboratuvara geçişteki geçersiz el pozları giderildi. Menüdeki konum kilidi, iki tur ve editörde çıkış tekrar sınandı.
- [x] Düzeltilen sürüm 1.2 (3) olarak derlendi. `Quest-Kur.cmd --check` APK ve ADB yolunu doğruladı. USB ile kurulum fiziksel cihaz bekliyor.
- [x] 16 Aralık'ta EXP001 için `SodiumStation` hazırlık aşamalarını, `SodiumReaction` ses ve efektleri üstlendi. 1.3 (4) APK üretildi. İmza, paket hizalaması ve kurulum aracı kontrol edildi.
- [ ] 16 Aralık öncesinde [Quest kurulum kılavuzundaki](QUEST-KURULUM.md) hesap, yetki, sürücü ve kablo kontrollerini tamamla.
- [ ] 16 Aralık'ta Quest 3 üzerinde menüleri, panelin okunabilirliğini, el ve kontrolcü takibini, tam deneyi ve çıkışı doğrula. Unity'nin Android için verdiği çift giriş sistemi uyarısını değerlendir.
- [ ] Yeni çalışmalar için `Assets/_Project` altında kal. Satın alınmış paketlere yeni davranışları prefab varyantıyla ekle. Mevcut dosyaları topluca taşıma. MVP boyunca yeni ücretli içerik ve gereksiz paket yükseltmesi yok.

## 2. İlk deneyle birlikte kurulacak ortak sistem

**Sahne mimarisi** — `MainMenu → ScenarioSelection → Laboratory Scene`. Tüm deneyler aynı masayı, XR düzenini ve rehber panelini paylaşır. Her deney için bir `ExperimentData` oluştur ve `ScenarioSelection` içindeki `ExperimentSelectionManager.experiments` listesine ekle. Seçilen veri laboratuvar yüklenince bir kez okunur. Laboratuvarı doğrudan açarsan varsayılan EXP001 başlar. `Experiment_Na_Water` yalnızca masaüstü önizlemesi için korunur ve APK dışında kalır.

| Parça | Uygulama kararı | Doğrulama |
|---|---|---|
| Laboratuvar | Mevcut `Laboratory Scene` temel alınır. Bir masa ve sabit başlangıç noktası. Aktif Meta kamera düzenini kullan, devre dışı XR Origin'i açma. | İlk APK laboratuvara doğrudan girer. Gözlükte tek görüntü ve erişilebilir masa. |
| Kontrol | Sanal beheri ve maşayı doğrudan kavra. Kontrolcüyle yakın tutuş öncelikli, mevcut el takibi korunur. İlk cihaz denemesinde daha güvenilir olanı seç. | Kullanıcı yer değiştirmeden tamamlar. İkinci giriş yöntemi teslim koşulu değildir. |
| Veri | Mevcut `ExperimentData` içine teori, iki `ChemicalData` referansı, adımlar, hedef, görsel etki, denklem ve sonuç ekle. Kimyasal adı, formülü, açıklaması ve uyarısını kartlarda mevcut kaynaktan oku. | Kimlikler benzersiz. Eksik içeriği olan senaryo seçimde görünmez. |
| Seçim | İlk hazır deney açılır. İkinci bir hazır deney eklenince oklarla kartlar arasında geçilir. | Yalnızca seçilen deneyin kartı görünür. |
| Akış | `ExperimentManager` adımları yönetir. Tanıtım → hazır → kavrandı → hedefe bırakıldı → gözlem → sonuç. Bir adımı yalnızca beklenen olay ilerletir. | Test amaçlı “Tamamla” düğmesine ihtiyaç kalmaz. Yanlış nesne ve tekrar temas sonucu tetiklemez. |
| Kap ve tepkime | `LiquidContainer` sıvıyı ve doluluk oranını tutar. Katı nesne kendine ait kimliği taşır. Hedef, bırakılan kimlik ile kaptaki kimliği deney tanımıyla karşılaştırır. | Katıyı sıvı miktarına eklemeden tanımlı görsel sonuç bir kez çalışır. Serbest karışım veya sürekli akış gerekmez. |
| Görsel | Altı kap prefabındaki başlangıç miktarı sıfır. Deney yüklenirken sıvıyı ve miktarı açıkça ata. `Beaker liquid` gibi alt nesneleri boş, kısmi ve dolu durumlarla göster. | Sıfırda sıvı görünmez. Dolu kap ile veri tutarlıdır. Shader sorununda basit renkli model yeterlidir. |
| Geri alma | Sıfırlama, tutuşu ve efektleri sonlandırır. Nesne konumları, hızlar, sıvı, kartlar ve adım geri alınır. Düşen nesne masaya döner. | Deney ortasında ve sonuçtan sonra tekrar çalışır. Başka senaryoya önceki durum taşınmaz. |

**Ortak sistemin başarı ölçütü** — İkinci deney eklenirken yeni C# sınıfı veya sahne gerekmemesi. Gerekirse ikinci deneyi eklerken eksik ortak davranışı bir defa tamamla ve değişikliği kaydet. İlk deney çalışmadan genel kimya motoru kurmaya zaman harcama.

## 3. Deney içeriği

Her deneyde **kısa teori, adım adım yönerge, kimyasal kartları, güvenlik uyarısı, dengelenmiş denklem ve sonuç ekranı** bulunur. Girişte simülasyon sınırını açıkla. Görünür nesne sanal bir temsil. Doğrudan kavrama gerçek laboratuvar davranışı olarak öğretilmez. Sonuç ekranında “Ne gözledin?” ile “Bu ne anlama geliyor?” ayrı satırlarda yer alır.

| Sıra | Sanal senaryo | Temsil edilecek gözlem ve kazanım | Denklem ve içerik kaynağı |
|---|---|---|---|
| EXP001 · kesin | Sodyum ve su | Kabarcıkları hidrojenle, küreselleşmeyi ısı çıkışıyla ilişkilendir. Olası tutuşma ayrı bir canlandırmadır. | 2Na + 2H₂O → 2NaOH + H₂ · [Chemguide](https://www.chemguide.co.uk/inorganic/group1/reacth2o.html) |
| EXP002 · öneri | Magnezyum ve hidroklorik asit | Aynı gaz efekti, farklı başlangıç maddeleri ve ürünler. Denklemden ortak gazı bul. | Mg + 2HCl → MgCl₂ + H₂ · [Royal Society of Chemistry](https://edu.rsc.org/experiments/the-rate-of-reaction-of-magnesium-with-hydrochloric-acid/1916.article) |
| EXP003 · öneri | Magnezyum ve bakır(II) sülfat | Metal yüzeyinde bakır görünümü ve çözeltide renk değişimi. Yer değiştirme ile gaz çıkışını ayırt et. | Mg + CuSO₄ → MgSO₄ + Cu · [Royal Society of Chemistry](https://edu.rsc.org/download?ac=546504) |

İkinci ve üçüncü senaryoda ortak magnezyum modelini kullan. Etkiler nitel ve temsili. Gerçek tehlike düzeylerini eşit kabul etme. Öğretim içeriği ve uyarıları yayımlamadan önce kimya öğretmeniyle gözden geçir. MEB kazanımı eşleştirmesi henüz yapılmadı.

## 4. Günlük program

14–31 Aralık arasında 14 hafta içi günü ve 4 hafta sonu günü var. Her hafta sonu günü 3 saat varsayımıyla **26 saat**. Bugün ve 1 Ocak geliştirme bütçesine dahil değil. Hafta sonu toplam 3 saatse aşağıdaki kısa plan **20 saat**. Derlemeyi mümkün olduğunca başka işle eş zamanlı yürüt.

| Tarih | Saat | Oturum sonunda elde edilecek çıktı |
|---|---:|---|
| 14 Pzt | 1 | `MainMenu` sahnesinden başla. Menü geçişlerini, simgenin hedefe bırakılmasını, masaya dönüşü ve tekrar oynamayı simülatörde kontrol et. ARBİS ve izin kapsamını kontrol et. |
| 15 Sal | 1 | Simülatör geri bildirimini değerlendir. Değişiklik gerekirse APK’yı yeniden üretip doğrula. Gözlük için kablo ve kurulum yetkisini kontrol et. |
| **16 Çar** | 1 | **Quest 3 oturumu A.** Kurulum, bilgisayardan bağımsız açılış, görüntü, masa konumu ve kavrama. Sonuçları [test çizelgesine](TESTLER.md) yaz. EXP001 bu oturum için şart değil. |
| 17 Per | 1 | Cihazdaki engelleri önceliklendir. Menü yüksekliğini, yazı boyutunu ve hedef hassasiyetini kullanıcı gözlemine göre düzelt. |
| 18 Cum | 1 | Kimyasal bilgi kartlarını gözden geçir. EXP001'de yanlış hedef ve tekrar testlerini tamamla. |
| 19 Cmt | 3 | Sanal sodyum, dolu kap, tek seferlik gözlem ve sıfırlamayı simülatörde dene. Teori, kart ve uyarı panelini bağla. Raporun problem ve amaç taslağını aç. |
| 20 Paz | 3 | EXP001 yönerge, denklem, sonuç ve tekrar dahil uçtan uca çalışıyor. İlk kararlı sürüm ve ekran kaydı saklandı. Rapor yöntem taslağı var. |
| 21 Pzt | 1 | İlk deneydeki aksaklıklar giderildi. Yeni deney ekleme adımları ve gerekli veri alanları sabitlendi. |
| 22 Sal | 1 | EXP002 verisi ve kimyasal kartları bağlandı. Yeni kod gerekip gerekmediği kaydedildi. |
| 23 Çar | 1 | EXP003 verisi ve kaplama görünümü eklendi. İçerik kaynakları kontrol edildi. |
| 24 Per | 1 | Masa üzerindeki deney seçimi, tekrar ve seçim ekranına dönüş çalışıyor. Ardışık deneylerde durum sızıntısı kontrol edildi. |
| 25 Cum | 1 | Üç senaryo simülatörde sınandı, sonuçlar kaydedildi. Cihaz adayı APK ve önceki çalışan sürüm hazır. |
| 26 Cmt | 3 | Cihaz oturumu B için önerilen gün, erişim henüz kesinleşmedi. Her senaryo için tekrarlar, okunabilirlik ve yeniden başlatma testleri. Kanıt görüntüleri ve hata listesi. |
| 27 Paz | 3 | Kritik hatalar ve son tekrarlar. Kapsam kapatıldı. Raporun bulgular tablosu ve sınırlılıkları yazıldı. |
| 28 Pzt | 1 | Raporun problem, ilgili çalışmalar, özgün katkı ve yöntem bölümleri gerçek uygulamayla eşleştirildi. |
| 29 Sal | 1 | Ölçümlerden bulgular ve sonuç yazıldı. Kaynakça, kullanılan varlıklar ve geliştirme desteği kayda geçirildi. |
| 30 Çar | 1 | Özet ve rapor PDF kontrolü, varsa kısa demo videosu. Ek cihaz günü varsa son APK doğrulaması öncelikli. |
| 31 Per | 1 | Teslim paketi açılarak kontrol edildi. Başvuru alanları ve dosyalar gözden geçirildi. Kaynak sürümü, APK, testler ve rapor eşleştirildi. |
| 1 Ocak Cum | 0 | İç teslim. Planlı özellik geliştirmesi yok. Başvuru sahibi TYBS yükleme ve onay durumunu kontrol eder. |

**20 saatlik seçenek** — 19, 20, 26 ve 27 Aralık oturumlarını 90'ar dakikaya indir. İlk hafta sonu cihazda saptanan sorunlar ve tek deney, ikinci hafta sonu test ve bulgular öncelikli. Hazır tek panel kullan, isteğe bağlı videoyu ve 4–5. deneyleri çıkar. Üç deney hedefi korunur, testten geçmeyenler teslim kapsamına alınmaz.

**Cihaz günü değişirse** — Tarihi beklemeden ilk erişimde A oturumunu yap. O günün diğer görevlerini hafta sonuna taşı. Tek erişim varsa önce kurulum, ardından EXP001 ve tekrar, sonra diğer senaryolar. Cihazda denenmeyen sürümü açıkça etiketle. [Test sırası ve aksaklıklar](TESTLER.md).

## 5. Başvuru ve sorumluluklar

**Teknik araştırma sorusu** — Ortak bir VR etkileşim sistemi, farklı kimya senaryolarında doğru sanal temasın sonucu yalnızca bir kez üretmesini, yönergelerin sıralı ilerlemesini ve deneyin tutarlı biçimde tekrarlanmasını sağlayabiliyor mu?

Özgün katkı adayını mevcut sanal laboratuvarlarla karşılaştır. Deney başına eklenen dosyaları, ortak etkileşimin hangi senaryolarda yeterli olduğunu ve doğrulama bulgularını raporla. Öğrencilerden veri toplamadan yapılan geliştirici testleriyle yalnızca teknik sonuçları değerlendir. Öğrenme başarısında artış veya öğrenci memnuniyeti iddiası kurma.

- **Sen** — Proje kararları, kodu anlama ve doğrulama, Unity sahnesi, cihaz testleri, kendi bulguların, rapor ve başvuru onayı. Her oturum sonunda neyi neden değiştirdiğini ve ne gözlediğini yaz.
- **Codex desteği** — Teknik tasarım seçenekleri, birlikte kod inceleme, hata ayıklama, doğrulama ve kısa açıklamalar. Kullanılan desteği ve kendi katkılarını ayır. Kaynakları ve araç çıktılarını kontrol et.
- **GitHub** — Her doğrulanmış aşama sonunda ilgili kaynak dosyalarını ayrı bir commit ile kaydet ve uzak depoya gönder. İlgisiz yerel değişiklikleri, derleme çıktılarını ve geçici araçları dışarıda bırak. Çakışmada uzak geçmişi koru.
- **14 Aralık önceliği** — Lise öğrencileri hedef kitle olduğundan [çağrının 4.2.7–4.2.9 maddelerini](https://tubitak.gov.tr/sites/default/files/2026-10/2204_A_cagri_duyurusu_2026-2027.pdf#page=9) kontrol et. Katılımcısız teknik doğrulama için izin kapsamını okul ve gerekirse TÜBİTAK ile netleştir. Otomatik muafiyet varsayma. Gerekli izin ve onamlar olmadan öğrenci araştırmasına geçme. [MEB izin sistemi](https://arastirmaizinleri.meb.gov.tr/).
- **Başvuru** — [2027 çağrısı](https://tubitak.gov.tr/sites/default/files/2026-10/2204_A_cagri_duyurusu_2026-2027.pdf) ve [proje rehberi](https://tubitak.gov.tr/sites/default/files/2026-10/2204A_proje_rehberi_2027.pdf) esas alınır. Başvuruda öğrencinin kendi becerisiyle tamamladığı ve açıklayabildiği kapsamı sun. Marka tanıtımından kaçın. Başlık en çok 15 kelime, özet 150–250 kelime, rapor Türkçe ve şablona uygun tek PDF, 2–20 sayfa. Belge adı kişisel bilgi içermesin ve 25 karakteri aşmasın. PDF üst sınırı 10 MB. İsteğe bağlı MP4 en çok 3 dakika ve 10 MB.
- **Takvim** — [TÜBİTAK 2204-A](https://tubitak.gov.tr/tr/yarismalar/2204-lise-ogrencileri-arastirma-projeleri-yarismasi) son başvuru tarihi 4 Ocak 2027 saat 17.30. 1 Ocak iç teslim. Ek süreyi yükleme, belge ve son onay sorunları için koru. Değişiklikten sonra onayın tamamlandığını tekrar kontrol et.
