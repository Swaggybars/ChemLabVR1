# ChemLabVR · 1 Ocak 2027 teslim planı

**Hedef** — Öğrenci sanal laboratuvarda tehlikeli bir olayı güvenle gözlemler, tahminini sınar ve sonucunu açıklar. 1 Ocak için ana hedef yedi deney, yedek kapsam beş deney. Sekizinci senaryo yalnızca testlere zaman kalırsa eklenecek.

**19 Aralık 2026** — EXP001 ortak dolabı, güvenlik kontrolünü ve iki soruyu kullanıyor. [Test kayıtları](TESTLER.md). Son oynanış değişiklikleri Unity projesinde. Geliştirici açıkça isteyene kadar APK üretimi bekliyor. Testler Unity ve Air Link üzerinden yapılacak.

**27 Aralık akşamı kapsamı kapat.** Tamamlanmayan kartları gizle. Son iki günü test, düzeltme ve sunuma ayır.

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
- [ ] Air Link üzerinden iki elle düğmeleri, raf değiştirmeyi, yanlış malzemenin geri dönüşünü, sıra takibini ve tekrar denemeyi doğrula.
- [ ] Yeni çalışmalar için `Assets/_Project` altında kal. Satın alınmış paketlere yeni davranışları prefab varyantıyla ekle. Mevcut dosyaları topluca taşıma. MVP boyunca yeni ücretli içerik ve gereksiz paket yükseltmesi yok.

## 2. İlk deneyle birlikte kurulacak ortak sistem

**Sahne mimarisi** — `MainMenu → ScenarioSelection → Laboratory Scene`. Tüm deneyler aynı masayı, XR düzenini ve rehber panelini paylaşır. Her deney için bir `ExperimentData` oluştur ve `ScenarioSelection` içindeki `ExperimentSelectionManager.experiments` listesine ekle. Seçilen veri laboratuvar yüklenince bir kez okunur. Laboratuvarı doğrudan açarsan varsayılan EXP001 başlar. `Experiment_Na_Water` yalnızca masaüstü önizlemesi için korunur ve APK dışında kalır.

| Parça | Uygulama kararı | Doğrulama |
|---|---|---|
| Laboratuvar | Mevcut `Laboratory Scene` temel alınır. Bir masa ve sabit başlangıç noktası. Aktif Meta kamera düzenini kullan, devre dışı XR Origin'i açma. | İlk APK laboratuvara doğrudan girer. Gözlükte tek görüntü ve erişilebilir masa. |
| Kontrol | Sanal beheri ve maşayı doğrudan kavra. Kontrolcüyle yakın tutuş öncelikli, mevcut el takibi korunur. İlk cihaz denemesinde daha güvenilir olanı seç. | Kullanıcı yer değiştirmeden tamamlar. İkinci giriş yöntemi teslim koşulu değildir. |
| Veri | Mevcut `ExperimentData` içine teori, iki `ChemicalData` referansı, adımlar, hedef, görsel etki, denklem ve sonuç ekle. Kimyasal adı, formülü, açıklaması ve uyarısını kartlarda mevcut kaynaktan oku. | Kimlikler benzersiz. Eksik içeriği olan senaryo seçimde görünmez. |
| Seçim | İlk hazır deney açılır. İkinci bir hazır deney eklenince oklarla kartlar arasında geçilir. | Yalnızca seçilen deneyin kartı görünür. |
| Akış | `ExperimentManager` adımları yönetir. Tanıtım → güvenlik → tahmin → malzemeler → hazırlık → kavrama → bırakma → gözlem → değerlendirme → geri bildirim → sonuç. Bir adımı yalnızca beklenen olay ilerletir. | Test amaçlı “Tamamla” düğmesine ihtiyaç kalmaz. Yanlış nesne ve tekrar temas sonucu tetiklemez. |
| Kap ve tepkime | `LiquidContainer` sıvıyı ve doluluk oranını tutar. Katı nesne kendine ait kimliği taşır. Hedef, bırakılan kimlik ile kaptaki kimliği deney tanımıyla karşılaştırır. | Katıyı sıvı miktarına eklemeden tanımlı görsel sonuç bir kez çalışır. Serbest karışım veya sürekli akış gerekmez. |
| Görsel | Altı kap prefabındaki başlangıç miktarı sıfır. Deney yüklenirken sıvıyı ve miktarı açıkça ata. `Beaker liquid` gibi alt nesneleri boş, kısmi ve dolu durumlarla göster. | Sıfırda sıvı görünmez. Dolu kap ile veri tutarlıdır. Shader sorununda basit renkli model yeterlidir. |
| Geri alma | Sıfırlama, tutuşu ve efektleri sonlandırır. Nesne konumları, hızlar, sıvı, kartlar ve adım geri alınır. Düşen nesne masaya döner. | Deney ortasında ve sonuçtan sonra tekrar çalışır. Başka senaryoya önceki durum taşınmaz. |

**Yeni deney bağlama** — Aynı laboratuvarda bir `ExperimentData` tanımla. `vesselId` ve `toolId` değerlerini `ExperimentStation.cabinet.stock` içindeki benzersiz kimliklerle eşleştir. İkişer ardışık kayıt bir raf oluşturur. Kapta `LiquidContainer`, tutulacak her nesnede `BenchItemReturn`, fizik gövdesi ve Meta kavrama bileşenleri gerekir. Hazır katı modeli yalnızca ilgili araçta göster. Dolum kaynağı, deneyin hedef kimyasalını kullanır.

`materials` alanına rehberin göstereceği malzemeleri yaz. `prediction` ve `assessment` için üçer seçenek, sıfırdan başlayan doğru yanıt indeksi ve açıklama tanımla. Öğrenci tahmini gözlem öncesinde kaydedilir, değerlendirmeden sonra iki yanıt açıklanır. Yanıtlar yalnızca o turda tutulur.

Mevcut akış kap, dolum ve araçla bırakmayı destekler. Özel görsel tepkime gerekiyorsa `ExperimentEffect` bileşenini deney masasının altına ekle ve `Kind` değerini senaryoyla eşleştir. Farklı ekipman veya işlem sırası gerektiren deneyleri ayrıca doğrula.

Her kimyasal için `ChemicalData.hazards` ve `storageFamily` alanlarını ürünün güvenlik bilgi formuyla karşılaştır. Deneye özgü ek tehlikeleri `ExperimentData.additionalHazards` alanına gir. `StorageGuide` matrisin genel sonucunu yorumlar. Yeni bir kimyasal çiftinde özel uyumsuzluk varsa bunu ayrıca tanımla. Öğrenci özeti gördükten sonra dört parçayı raftan alıp giyer.

EXP002, ikinci raftaki maşa yuvasını `dispenser` olarak kullanır. Yeni deneyler ölçüm sonuçlarını `ExperimentStation.Meter.Read` üzerinden ortak ekrana aktarabilir. İndikatör kullanılıyorsa rengi `LabMeasurements.UniversalIndicator` ile seç. Yalnız renk değişiyorsa `SetLiquidColor` yeterli. Deney sıfırlandığında `Meter.Hide()` ile başlangıç materyaline dön.

## 3. Deney içeriği

Her deneyde **kısa teori, adım adım yönerge, kimyasal kartları, güvenlik uyarısı, dengelenmiş denklem ve sonuç ekranı** bulunur. Girişte simülasyon sınırını açıkla. Görünür nesne sanal bir temsil. Doğrudan kavrama gerçek laboratuvar davranışı olarak öğretilmez. Sonuç ekranında “Ne gözledin?” ile “Bu ne anlama geliyor?” ayrı satırlarda yer alır.

| Sıra | Sanal senaryo | Temsil edilecek gözlem ve kazanım | Denklem ve içerik kaynağı |
|---|---|---|---|
| EXP001 · kesin | Sodyum ve su | Kabarcıkları hidrojenle, küreselleşmeyi ısı çıkışıyla ilişkilendir. Olası tutuşma ayrı bir canlandırmadır. | 2Na + 2H₂O → 2NaOH + H₂ · [Chemguide](https://www.chemguide.co.uk/inorganic/group1/reacth2o.html) |
| EXP002 | Asit ve baz | Eşdeğerlikteki pH ve sıcaklık ile baz fazlasındaki değerleri karşılaştır. | HCl + NaOH → NaCl + H₂O · [Scranton Üniversitesi](https://www.scranton.edu/faculty/baumann/courses/labs/360_2.pdf) |
| EXP003 | Hidrojen peroksitin parçalanması | Katalizörlü ve katalizörsüz örneklerde hızı ve toplam oksijen miktarını ayırt et. | 2 H₂O₂ → 2 H₂O + O₂ · [Washington Üniversitesi](https://chem.washington.edu/lecture-demos/decomposition-h2o2-mno2) |
| EXP004 | Kuru buz | Süblimleşme ve sis oluşumunu ayırt et. | CO₂ (katı) → CO₂ (gaz) · [Rutgers](https://chem.rutgers.edu/cldf-demos/1029-cldf-demo-fog-formation) |
| EXP005 | Bakır ve nitrik asit | Kapalı gösterimde bakırın ve çözeltinin rengini izle. | [Redoks gösterimi](https://www2.chem.wisc.edu/deptfiles/genchem/demonstrations/Gen_Chem_Pages/04chemrxnpage/nitric_acid_acts_on_copper.htm) |
| EXP006 | Şekerin karbonlaşması | Kararma ve kabarma evrelerini karşılaştır. | [Sakkarozun dehidrasyonu](https://www.chemdemoroom.web.illinois.edu/demos/dehydration-of-sucrose.pdf) |
| EXP007 | CO₂ ve basınç | Gaz çıkışı, hacim ve basınç arasındaki ilişkiyi yorumla. | [Gaz yasaları](https://courses.ems.psu.edu/meteo300/node/644) |
| EXP008 | Termit | Uzaktan sanal gösteride ışık ve soğumayı gözlemle. | ΔH < 0 · [Stanford](https://chemistry.stanford.edu/news/chemistry-pictures-unleashing-power-thermite) |

EXP001–008 aynı laboratuvarda çalışıyor. `OnFilling` dolum görünümünü, `Prime` dolum sonrası ilk ölçümü hazırlar. Kapalı gösterimlerde dolum yerine sanal hazne etkinleşir. EXP008'de kap ve araç yuvaları izleme modülüne ve kumandaya ayrılır. [Test çizelgesinde](TESTLER.md) model varsayımları ve cihaz kontrolleri var. Bilimsel içeriği ve uyarıları öğretmenle gözden geçir.

## 4. Günlük program

20–29 Aralık arasında yedi hafta içi günü birer saat, üç hafta sonu günü üçer saat. Toplam 16 saat.

| Tarih | Saat | Hedef |
|---|---:|---|
| 20 Aralık | 3 | Ortak sistem ve sodyum için gerçek kontrolcü doğrulaması. |
| 21–25 Aralık | 5 | Sekiz senaryoyu Meta simülatöründe kontrol et. Erişim olduğunda Air Link üzerinden önce kavrama, hedef, okunabilirlik ve performans testlerini yap. |
| 26 Aralık | 3 | Testlerde bulunan sorunları düzelt. Tekrarlanabilir deney turlarını kaydet ve rapordaki gözlemleri model verilerinden ayır. |
| 27 Aralık | 3 | Sorular, rehberler, arayüz, deneyler arası geçiş ve kapsam kararı. |
| 28–29 Aralık | 2 | Air Link, hata düzeltmeleri, test kanıtları ve tanıtım. |
| 30–31 Aralık | 2 | Yedek süre, rapor ve teslim kontrolü. |

## 5. Başvuru ve sorumluluklar

**Teknik araştırma sorusu** — Ortak bir VR etkileşim sistemi, farklı kimya senaryolarında doğru sanal temasın sonucu yalnızca bir kez üretmesini, yönergelerin sıralı ilerlemesini ve deneyin tutarlı biçimde tekrarlanmasını sağlayabiliyor mu?

Özgün katkı adayını mevcut sanal laboratuvarlarla karşılaştır. Deney başına eklenen dosyaları, ortak etkileşimin hangi senaryolarda yeterli olduğunu ve doğrulama bulgularını raporla. Öğrencilerden veri toplamadan yapılan geliştirici testleriyle yalnızca teknik sonuçları değerlendir. Öğrenme başarısında artış veya öğrenci memnuniyeti iddiası kurma.

- **Sen** — Proje kararları, kodu anlama ve doğrulama, Unity sahnesi, cihaz testleri, kendi bulguların, rapor ve başvuru onayı. Her oturum sonunda neyi neden değiştirdiğini ve ne gözlediğini yaz.
- **Codex desteği** — Teknik tasarım seçenekleri, birlikte kod inceleme, hata ayıklama, doğrulama ve kısa açıklamalar. Kullanılan desteği ve kendi katkılarını ayır. Kaynakları ve araç çıktılarını kontrol et.
- **GitHub** — Her doğrulanmış aşama sonunda ilgili kaynak dosyalarını ayrı bir commit ile kaydet ve uzak depoya gönder. İlgisiz yerel değişiklikleri, derleme çıktılarını ve geçici araçları dışarıda bırak. Çakışmada uzak geçmişi koru.
- **14 Aralık önceliği** — Lise öğrencileri hedef kitle olduğundan [çağrının 4.2.7–4.2.9 maddelerini](https://tubitak.gov.tr/sites/default/files/2026-10/2204_A_cagri_duyurusu_2026-2027.pdf#page=9) kontrol et. Katılımcısız teknik doğrulama için izin kapsamını okul ve gerekirse TÜBİTAK ile netleştir. Otomatik muafiyet varsayma. Gerekli izin ve onamlar olmadan öğrenci araştırmasına geçme. [MEB izin sistemi](https://arastirmaizinleri.meb.gov.tr/).
- **Başvuru** — [2027 çağrısı](https://tubitak.gov.tr/sites/default/files/2026-10/2204_A_cagri_duyurusu_2026-2027.pdf) ve [proje rehberi](https://tubitak.gov.tr/sites/default/files/2026-10/2204A_proje_rehberi_2027.pdf) esas alınır. Başvuruda öğrencinin kendi becerisiyle tamamladığı ve açıklayabildiği kapsamı sun. Marka tanıtımından kaçın. Başlık en çok 15 kelime, özet 150–250 kelime, rapor Türkçe ve şablona uygun tek PDF, 2–20 sayfa. Belge adı kişisel bilgi içermesin ve 25 karakteri aşmasın. PDF üst sınırı 10 MB. İsteğe bağlı MP4 en çok 3 dakika ve 10 MB.
- **Takvim** — [TÜBİTAK 2204-A](https://tubitak.gov.tr/tr/yarismalar/2204-lise-ogrencileri-arastirma-projeleri-yarismasi) son başvuru tarihi 4 Ocak 2027 saat 17.30. 1 Ocak iç teslim. Ek süreyi yükleme, belge ve son onay sorunları için koru. Değişiklikten sonra onayın tamamlandığını tekrar kontrol et.
