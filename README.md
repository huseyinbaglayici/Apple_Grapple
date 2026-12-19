# Apple Grapple Case Study

## Teslim sonrası iyileştirmeler

Bu dalda yatay ekranlarda açılış logosunun kesilmesini, menü öğelerinin üst üste gelmesini ve sonuç ekranındaki
düğmenin ekran dışına taşmasını düzelttim. Oyuncu ve düşmanlar artık yürüdükleri yerde kumda iz bırakıyor.

### Açılış ve ana menü · 16:9

| İlk teslim · `main` | Teslim sonrası · `feat/post-submission-improvements` |
| --- | --- |
| ![İlk teslimde açılış logosu üstten kesiliyor](docs/screenshots/boot-before.png) | ![Açılış görseli tam boy görünüyor, yanları bulanık fon dolduruyor](docs/screenshots/boot-after.png) |
| ![İlk teslimde yatay ana menü](docs/screenshots/menu-before.png) | ![Yatay ana menüde başlık, karakter ve Play düğmesi](docs/screenshots/menu-after.png) |

**Açılış** — Yatay ekranda `Fit In Parent` görseli oranını bozmadan ekrana sığdırıyor. Yan boşlukları önceden
hazırlanmış bulanık bir fon dolduruyor. Dikey 9:16 ekranda önceki tam ekran yerleşimi korunuyor.

### Oyun içi yönlendirme ve sonuç ekranı · 16:9

| İlk teslim | Teslim sonrası |
| --- | --- |
| ![Yönlendirme oyuncuyu kapatıyor ve el ekranın altında kesiliyor](docs/screenshots/hud-before.png) | ![Oyuncu, yönlendirme ve el aynı anda görünüyor](docs/screenshots/hud-after.png) |
| ![Victory başlığı ve Continue düğmesi ekrana sığmıyor](docs/screenshots/win-before.png) | ![Victory başlığı ve Continue düğmesi tamamen görünüyor](docs/screenshots/win-after.png) |

**Arayüz** — Açılış, menü, oyun içi HUD ve sonuç ekranlarında Canvas Scaler'ın `Expand` ayarını kullandım.
Ekran genişledikçe arayüzün kullanabileceği yatay alan artıyor. Menüdeki desen bu alanı tekrar ederek dolduruyor.

### Kum izleri ve geniş ekran desteği

| İlk teslim · Çitin solunda zemin bitiyor | Teslim sonrası · Kum ekranın kenarına kadar uzanıyor |
| --- | --- |
| ![Solda kumun bittiği yerde yeşil bir şerit görünüyor](docs/screenshots/play-before.png) | ![Soldaki boşluk kumla kaplı ve düşmanın izlediği yol kumda görünüyor](docs/screenshots/play-after.png) |

Oyuncu ve düşmanlar için iz yarıçapını `UnitStatsConfig` üzerinden ayrı ayrı ayarlayabilirsiniz. Üç profilde de
başlangıç değeri kılıç fırçasının %75'i. Kamera oyuncuyu çite kadar takip ettiğinde 21:9 ekranda zeminin bitmemesi
için her iki yandaki düz kum payını 12 hücreden 46 hücreye çıkardım. Çitin dışındaki kazılabilir alan hâlâ 4 hücre.

<details>
<summary>Görüntüler nasıl alındı?</summary>

İlk teslim (`1370d77`) ve bu dal (`36088df`) için Unity 6000.0.85f2 ile ayrı Windows derlemeleri aldım.
Aynı rastgele sayı tohumu ve 1280 × 720 çözünürlükle çalıştırdım. Geçici çekim kodu, zafer ekranını
oyunun mevcut sonuç akışıyla açtı ve görüntüleri Unity kamerasından kaydetti. Çekim kodu projeye dahil değil.

</details>

## Dal kapsamı

- `main` — istenen case: player + 3 enemy, sword bubble toplama, çarpışan kılıçların ikisinin de kırılması, 4 state'li
  enemy AI (Wander/CollectSword/Attack/Flee), rastgele tile yerleşimi ve ScratchCard ile kum kazıma; ek olarak boot
  loading, menü, pause/settings, win/lose ekranları, level inspector'ı, AI gizmo'ları ve unit testler.
- `feat/game-feel-shaders` — ekstralar: hit flash, death dissolve, bubble wobble ve grass sway shader'ları. Referans
  videodaki feel'dan uzaklaştırdığı için main dışında tuttum.
- `feat/post-submission-improvements` — İlk teslim üzerine ekran uyumu ve kum izleri eklendi. Shader denemeleri
  kendi dalında kaldı.

## How to Run

Herhangi bir sahnede Play'e basın, editor oyunu her zaman `Starter` sahnesinden başlatır. Yön, ekrana basılı tutup
sürüklenen joystick ile veriliyor; F1 debug panelini açar.

<details>
<summary><b>Development Log</b></summary>

- **Setup (Nov 28)** — Proje kurulumu, plugin ve asset import, eski template'in projeye alınıp case'e göre düzenlenmesi.
- **Day 1 (Nov 29)** — Boot composition root + sahne geçişleri, level/unit config'leri, tile + çit + kum haritası, unit
  hareketi/can/hit feedback, dönen kılıçlar (clash + break), sword bubble'lar.
- **Day 2 (Nov 30)** — Enemy AI (Wander/CollectSword/Attack/Flee), win/lose akışı.
- **Day 3 (Dec 1)** — HUD, sonuç ekranları, pause popup'ları.
- **Day 4 (Dec 2)** — Menü + level inspector, EditMode/PlayMode testleri, ScratchCard mesh buffer düzeltmesi, AI
  kararlılığı + tehdit düzeltmeleri, elle bubble yerleşimi, boot loading ekranı, ölüm drop'larının katile emilmesi.

</details>

## Architecture

- **BootSceneController** — Starter sahnesindeki entry point. Servisleri kurup `AppServices`'e kaydeder; save'deki
  onboarding bayrağına göre ilk oyun bitene kadar direkt Gameplay'e, sonra Menu'ye gider.
- **SceneTransitionService** — Sahneleri additive yükler; geçişte loading ekranını gösterir, pool'u geri toplar ve
  müziği değiştirir.
- **GameplaySceneController** — Gameplay sahnesindeki entry point. Map, unit ve pickup factory'yi level config'ten kurup
  bağımlılıklarını `Init` ile geçirir; game state'i (WaitingForInput → Playing → Won/Lost) tutar ve sonucu `UnitDied`
  event'inden belirler.
- **Unit** — Player ve Enemy aynı `Unit` prefab'ının variant'ları; tek fark onları süren controller
  (`PlayerJoystickController` / `UnitAIController`).
- **Weapon** — `SwordGroupController` kılıçları gövdenin etrafında eşit açıyla döndürür; `RotatingSwordController` başka
  bir kılıca değerse ikisi de kırılır, gövdeye değerse hit sayılır.
- **Map** — Tile'ları rastgele döşer ve çitleri kurar. `MapSandController` kılıçların, oyuncunun ve düşmanların
  son konumlarını ayrı ayrı takip edip izlerini ScratchCard ile çizer.
- **Pickup** — `PickupItemFactoryController` başlangıç kümelerini, oyun içi rastgele spawn'ları ve ölen unit'ten çıkan 3
  bubble'ı `PoolService` üzerinden spawn eder; ölüm drop'ları katile emilir.
- **Core** — EventBus, pooling, state machine, save/settings ve audio. Katmanlar ayrı assembly'lerde, bağımlılık tek
  yönlü: Game → Common → Core.
- **Editor tooling** — Runtime ve editor kodu ayrı assembly'lerde (`Project.*` / `Project.Editor`); `[DrawGizmo]` AI'ın
  state'ini ve hedeflerini Scene view'da çizer, build'e girmez. Level inspector'ı spawn noktalarını ve bubble'ları Scene
  view'da sürüklenebilir yapar.

## AI States

Karar her think'te öncelik sırasıyla verilir: **Flee > Attack > CollectSword > Wander**.

| State        | Davranış                                                                          | Geçiş                                                                           |
|--------------|-----------------------------------------------------------------------------------|---------------------------------------------------------------------------------|
| Wander       | Rastgele noktalara yürür; kılıcı varsa rakibe doğru gider.                        | Bubble görünce → **CollectSword**, rakip yaklaşınca → **Attack** ya da **Flee** |
| CollectSword | En yakın boş bubble'a gider; tehdide daha yakın olanları atlar.                   | 6 kılıca ulaşınca ya da bubble kalmayınca → **Wander**                          |
| Attack       | Rakibin 0.3 sn sonraki konumuna yönelir.                                          | Rakip 11 birimden uzaklaşırsa ya da güçlenirse → **Wander**                     |
| Flee         | 16 yönden tehditlere en uzak, çite takılmayan yönü seçer; yoldaki bubble'ı kapar. | Tehditler 9 birimin dışına çıkınca → yeniden karar                              |

## Kararlar & Trade-off'lar

**No DI framework** — Zenject/Reflex gibi bir DI framework'ü bu scope için overkill'di: servis sayısı az ve hepsi tek
yerden (BootSceneController) kuruluyor. Okunabilirlik ön planda olduğundan servisleri statik bir `AppServices`
registry'sine kaydettim. MonoBehaviour'lar Instantiate edilince constructor argümanı alamadığı için sahnedeki
bağımlılıklar `Init` üzerinden geçiyor.

```csharp
// BootSceneController.cs — Awake(): servisler tek yerde kurulur
AppServices.Register(_audio);
AppServices.Register(new SettingsService(_audio));
AppServices.Register(pools);
AppServices.Register(popups);
AppServices.Register(new ProgressService());
AppServices.Register(flow);
```

**Tek güç kuralı** — "Kim kimden güçlü" kararı tek fonksiyonda; Flee, Attack ve Wander aynı kurala bakıyor. Önceden AI
kendinden güçlü rakibe saldırabiliyordu.

```csharp
// UnitStrengthRules.cs
public static bool IsOutgunned(int mySwords, int theirSwords) =>
    theirSwords > 0 && (mySwords == 0 || theirSwords - mySwords >= ClearLead);
```

**Histerezis** — Flee 8 birimde başlayıp 9'da, Attack 7'de başlayıp 11'de bitiyor. Eşikler aynıyken AI sınırda her frame
fikir değiştiriyordu.

```csharp
// UnitAIBrain.cs — Decide(): eşik mevcut state'e göre seçilir
var fleeDistance = current == UnitAIStateType.Flee
    ? _settings.FleeStopDistance
    : _settings.FleeStartDistance;
```

**ScriptableObject config'ler** — Level, unit stat, profil (nickname + bayrak), AI ve tile ayarları asset'te duruyor;
tuning inspector'dan yapılıyor, enemy başına stat/AI override verilebiliyor.

**Referans level + random spawn** — Level 01'i referans videoya göre kurdum: player, enemy'ler ve başlangıç bubble'ları
videodaki konumlarda. Spawn noktaları ve bubble yerleşimi isteğe bağlı; seçilmezse enemy'ler player'a göre, bubble'lar
map üzerinde rastgele spawn oluyor.

**Sword bubble spawn** — Başlangıç bubble'larını videodaki gibi yerleştirdikten sonra oyun içinde yenileri
geliyor: kümeler 16–28 sn'de bir kamera dışında, tekliler 6–12 sn'de bir unit'lerin arasında spawn oluyor. Küme, az
kılıcı olan unit'in yakınına daha yüksek ihtimalle düşüyor. Kaçan unit'e boost var: güçlü bir rakip tarafından
kovalanan unit varsa yeni küme %70 ihtimalle onun kaçtığı yönde spawn oluyor, kaçan tarafın dönüp savaşma şansı olsun
diye.

```csharp
// SwordBubblePlacement.cs — FindNewClusterCentre(): kovalanan varsa küme onun önüne
var aheadOfRunner = _runners.Count > 0 && Random.value < _settings.AheadOfRunnerChance;
var target = aheadOfRunner ? _runners[Random.Range(0, _runners.Count)] : PickWeighted();
```

## Zorluklar

Asıl hedef referans videoyla birebir aynı feel'ı yakalamaktı; en çok game design parametreleri ve AI zorladı.

- **AI karar titremesi** — Sınırdaki AI her frame state değiştiriyordu; başlama/bırakma eşiklerini ayırdım (histerezis),
  Flee'de de mevcut yöne küçük bir bonus verdim.
- **Tehdit tanımı** — Sadece en yakın rakibe bakıldığı için en yakın rakip zayıfken biraz uzaktaki güçlü unit gözden
  kaçıyordu; en yakın güçlü rakibi ayrıca tutmaya başladım.
- **Bubble yerleşimi** — Rastgele bubble'lar iç içe ve unit'lerin içinde spawn oluyordu; aralarına minimum mesafe,
  unit'lere clearance koydum. Referans creative video olduğu için başlangıç bubble'larını inspector'dan elle
  yerleştirilebilir yaptım.

## Tests

`Assets/Tests` — EditMode (21): spawn yerleşimi, güç kuralı, audio id'leri ve extension'lar. PlayMode (10): Gameplay
sahnesinde AI davranışları, bubble spawn'ı, ölüm drop'larının katile emilmesi ve camera shake. Window → General → Test
Runner'dan koşulur. UI ve sahne akışı kapsam dışı; davranış play üzerinden gözlemleniyor.

## Notlar

- **Tool'lar** — Skill olarak Graphify ve Caveman kullandım.
- **Asset'ler** — Boot ekranındaki ana görseli ve yükleme çubuğunu mağazadaki Apple Grapple'dan aldım.
  Yatay ekrandaki bulanık fonu, açılış ekranının renklerini referans alarak yapay zekâyla oluşturdum.
- **Mimari** — Daha önce Parking Loop'u deconstruct edip mimarisini incelemiştim. Bu yüzden sistemi sizin yapınızı
  benimseyerek, KISS ve SRP prensipleriyle, eskiden yazdığım template'i entegre ederek kurdum.
