# Pitchly – Veri Modeli

Bu belge, veri modelinde verilen kararları ve sebeplerini tablo tablo açıklar. Genel mimari ve ER diyagramı için [ARCHITECTURE.md](ARCHITECTURE.md) dosyasına bakın.

---

## 1. Bütün modelde geçerli ortak kararlar

| Karar | Neden |
|---|---|
| **İş verisinde `Guid`, referans verisinde `int`** | Guid'ler tahmin edilemez (`/reservations/6` denenemez) ve UUIDv7 olduğu için sıralı oluşur, index'i parçalamaz. İlçe ve olanak gibi seed edilen sabit verilerde ise `Id = 23` yazmak, Guid'den çok daha okunaklıdır. |
| **`required string` / `string?`** | `required`: Nesne oluşturulurken alan atanmazsa kod derlenmez. `string?`: Alan opsiyoneldir; veritabanında `NULL` olabilir. C#'taki zorunluluk, veritabanındaki `NOT NULL` kuralına birebir yansır. |
| **Navigation property'lerde `= null!`** | `required` olsaydı yeni kayıt oluştururken bütün ilişkili nesne verilmek zorunda kalırdı; oysa sadece ID verilir. `?` olsaydı her erişimde null kontrolü gerekirdi. `null!`, "EF Core yüklediğinde dolu olacak" demektir. |
| **Navigation property'ler sadece gerektiğinde** | Yalnızca `Facility.Pitches` çift yönlüdür; tesis sayfasında sahalar her zaman gösterilir. Diğer ilişkiler tek yönlüdür; "kullanıcının rezervasyonları" gibi sorgular doğrudan ilgili tabloya yazılır. |
| **`snake_case` isimler** (`EFCore.NamingConventions`) | PostgreSQL büyük harfli isimleri tırnaksız kabul etmez. Ham SQL'de (check ve exclusion constraint'ler) `deposit_amount` yazabilmek için. |
| **Fluent API, ayrı konfigürasyon sınıfları** | Entity sınıfları sade kalır. Filtreli index ve check constraint gibi ayarlar attribute'larla yazılamaz. |
| **Zamanlar UTC, `timestamptz`** | Saklarken UTC, gösterirken İstanbul saati. Npgsql UTC olmayan `DateTime` değerini reddeder; hata erken yakalanır. |
| **Para alanları `decimal(10, 2)`** | `double` kuruş hesabında yuvarlama hatası yapar. Hassasiyeti açıkça belirtmek niyeti netleştirir ve saçma büyüklükteki değerleri reddeder. |
| **Silme davranışı `Restrict`** | Cascade, tek bir kullanıcıyı silerken zincirleme olarak ödeme kayıtlarına kadar her şeyi silerdi. Restrict, ilişkili veri varken silmeyi reddeder. Silme yerine pasifleştirme (`IsActive`) kullanılır. |
| **Check constraint'ler** | API doğrulaması kullanıcıya anlaşılır mesaj göstermek içindir; veritabanı kısıtı ise kodda hata olsa bile verinin bozulmamasını garanti eden son savunma hattıdır. |
| **Enum'lar metin olarak saklanır** | `status = 'Confirmed'`, `status = 1`'den okunaklıdır. Enum'a araya yeni değer eklenince sayılar kayar ve eski kayıtların anlamı değişirdi; metinle bu risk yoktur. |

---

## 2. Tablolar

### `districts` ve `amenities` – Referans verisi

| Alan | Tip | Neden |
|---|---|---|
| `Id` | `int`, `ValueGeneratedNever()` | ID'ler seed'de elle verilir. Veritabanının sayacı bu değerlerden habersiz kalacağı için otomatik ID üretimi kapatılmıştır; aksi halde ileride "duplicate key" hatası alınırdı. |
| `Name` | `required string`, en fazla 50, **unique** | Aynı isimde iki kayıt olamaz. |

- **Neden ayrı tablo?** Serbest metin olsaydı "Kadıköy", "kadikoy", "KADIKÖY" diye farklı yazılır ve filtreleme bozulurdu.
- **Neden `HasData`?** Hiç değişmeyen, sabit ID'li veri; migration'ın parçasıdır.
- **Kural:** Seed edilmiş bir kaydın ID'si asla değiştirilmez; tesisler bu ID'lere bağlıdır.

### `users` ve Identity tabloları

| Karar | Neden |
|---|---|
| `ApplicationUser : IdentityUser<Guid>` | Identity'nin hazır alanlarını (e-posta, şifre hash'i) koruyup `FullName` ve `CreatedAt` eklemek için kalıtım. `<Guid>`, iş verisindeki Guid kararına uyum için. |
| `IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>` | Kullanıcı ve rol tablolarını tek satırla modele dahil etmek için. |
| `base.OnModelCreating` **ilk satırda** | Identity'nin kendi kuralları oradadır; çağrılmazsa primary key hataları alınır. İlk satırda olması, sonraki ayarların Identity'ninkileri ezebilmesi içindir. |
| `ToTable("users")` vb. | Identity tablo adlarını kendisi belirlediği için naming convention paketi bunları çevirmez (`AspNetUsers`). Adlar elle `snake_case` verilmiştir. |
| `normalized_email` | E-postanın büyük harfe çevrilmiş kopyası; büyük-küçük harf farkı olmadan arama için. Identity bunu dilden bağımsız (`ToUpperInvariant`) yapar ve Türkçe I problemine düşmez. |

### `facilities` – Tesisler

| Alan | Tip | Neden |
|---|---|---|
| `Name`, `Address`, `Phone` | `required string` (100 / 250 / 20) | Bunlar olmadan tesis listelenemez. |
| `Description` | `string?` (1000) | Opsiyonel. |
| `DepositAmount` | `decimal(10,2)`, ≥ 0 | Kaporayı her tesis kendi belirler. |
| `BookingWindowDays` | `int`, 1–60, varsayılan 14 | Kaç gün ilerisi için rezervasyon alınacağı (kayan pencere). |
| `CancellationDeadlineHours` | `int`, 0–168, varsayılan 24 | Bu süreden sonra yapılan iptalde kapora yanar. |
| `IsActive` | `bool`, varsayılan `true` | Silme yerine pasifleştirme. |
| `OwnerId` + `Owner` | FK + navigation, `Restrict` | Kullanıcı silinirse tesisler silinmez. |
| `DistrictId` + `District` | FK + navigation, `Restrict` | İlçe yalnızca tesiste tutulur; saha ve rezervasyonlar ilçeyi tesis üzerinden bilir (normalizasyon). |
| `Amenities` | `ICollection<Amenity> = []` | Çoka-çok ilişki. `= []`, listenin asla `null` olmaması için. |

**`facility_amenities` ara tablosu:** Bileşik anahtar `(amenity_id, facility_id)`; aynı tesise aynı olanak iki kez eklenemez. `facility_id` sağda kaldığı için EF Core o sütuna ayrıca index ekler.

### `pitches` – Sahalar

| Alan | Tip | Neden |
|---|---|---|
| `Name` | `required string` (50) | `(facility_id, name)` **unique**: Aynı tesiste iki "Saha 1" olamaz, farklı tesislerde olabilir. Bu index `facility_id` aramalarını da karşıladığı için ayrıca FK index'i gerekmez. |
| `IsIndoor` | `bool` | Kapalı/açık bilgisi sahaya aittir. |
| `PlayersPerSide` | `int`, 5–11 | Enum yerine sayı; her format geçerli, yeni format kod değişikliği gerektirmez. |
| `HourlyPrice` | `decimal(10,2)`, > 0 | Fiyat sahaya göre değişir. |
| `OpenTime`, `CloseTime` | **`TimeOnly`** | Tarihsiz saat. `DateTime` anlamsız bir tarih taşırdı; `TimeSpan` bir süredir, saat değil. |
| Tam saat kısıtları | `EXTRACT(MINUTE FROM ...) = 0` | Slotlar 60 dakika ve tam saat başıdır; 09:30 gibi değerler slot hesaplamasını belirsizleştirir. |
| `open_time <> close_time` | Check | Eşitlik "0 saat mi, 24 saat mi?" belirsizliği yaratır. `CloseTime < OpenTime` ise bilinçli olarak "gece yarısını geçiyor" demektir. |

### `reservations` – Rezervasyonlar

| Alan | Tip | Neden |
|---|---|---|
| `StartsAt`, `EndsAt` | `DateTime` (UTC) | `EndsAt` şimdilik hep +1 saattir; ileride çok saatli rezervasyonlar için ayrı tutulur. |
| `Status` | Enum, metin | `PendingPayment` → `Confirmed` / `Expired`, ya da `Cancelled`. |
| `HoldExpiresAt` | `DateTime?` | Yalnızca ödeme bekleme aşamasında anlamlı: 10 dakikalık tutma süresinin bitişi. |
| `TotalPrice`, `DepositAmount` | `decimal(10,2)` | **Snapshot:** Fiyat sonradan değişse bile geçmiş rezervasyonun fiyatı değişmez. |
| `CancelledAt`, `CancelledBy`, `CancellationReason` | Nullable | Yalnızca iptal edilen rezervasyonlarda dolu. `CancelledBy` kapora iadesini belirler; tesis iptal ederse her zaman iade edilir. |

| Kural | Nasıl | Neden |
|---|---|---|
| Çift rezervasyon olmasın | **Exclusion constraint** (`ex_reservations_no_overlap`), `[)` aralık, yalnızca `PendingPayment` ve `Confirmed` | Asıl amaç **race condition**: İki kullanıcının aynı slota aynı anda tıklaması. "Önce kontrol et, sonra kaydet" tek başına yetmez; kontrol kaydetme anının içinde olmalıdır. `[)` sayesinde arka arkaya maçlar (20–21, 21–22) çakışmış sayılmaz. |
| Aynı anda tek ödeme bekleyen rezervasyon | Kısmi unique index (`WHERE status = 'PendingPayment'`) | Ödeme yapmadan bütün slotları tutup kilitlemeyi engellemek için. |
| `ends_at > starts_at`, fiyat kuralları | Check | Saçma verinin hiçbir koşulda yazılmaması için. |
| "Bekliyorsa tutma süresi dolu", "İptal edildiyse detaylar dolu" | `NOT A OR B` kalıbında check | "A ise B" kurallarının SQL karşılığı. |
| `(pitch_id, starts_at)`, `(user_id, starts_at)` | Bileşik index | "Sahanın o günkü rezervasyonları" ve "kullanıcının rezervasyonları" sorguları için. |

> ⚠️ Exclusion constraint, `AddReservations` migration'ına `migrationBuilder.Sql(...)` ile elle eklenmiştir ve EF Core snapshot'ında yer almaz.

### `payments` – Ödemeler

| Alan | Tip | Neden |
|---|---|---|
| `Type` | `Charge` / `Refund` | İade, ödemeyi değiştirmek yerine **ayrı bir satırdır** (muhasebedeki "ters kayıt"). |
| `Status` | `Pending` / `Succeeded` / `Failed` | Tutar ve tür asla değişmez; durum yalnızca `Pending`'den bir kez değişir. |
| `Provider` | `string` | Enum değil; sağlayıcı eklenebilir veya değişebilir. |
| `ProviderReference` | `string?` | İade için sağlayıcıya verilecek numara; sağlayıcıya ulaşmadan önce yoktur. |
| `(provider, provider_reference)` unique | Index | **Idempotency:** Webhook'lar "en az bir kez" teslim edilir; aynı bildirim iki kez gelirse ikinci kayıt reddedilir. PostgreSQL'de `NULL`'lar birbirine eşit sayılmadığı için referansı olmayan kayıtlar birbirini engellemez (SQL Server'da varsayılan davranış farklıdır). |

---

## 3. Migration'larla ilgili kurallar

| Kural | Açıklama |
|---|---|
| Migration'lar **artımlıdır** | Her migration yalnızca bir önceki snapshot ile mevcut model arasındaki farkı içerir. `Down` metodundaki `DropTable` satırları yalnızca geri alırken çalışır. |
| **Snapshot** ve **`__EFMigrationsHistory`** farklıdır | Snapshot "model şu an nasıl?" sorusunu (yeni migration oluştururken), history tablosu "bu veritabanına hangi migration'lar uygulandı?" sorusunu (uygularken) cevaplar. |
| Uygulanmamış migration silinebilir | `dotnet ef migrations remove` snapshot'ı da geri alır. Dosyalar elle silinmez. |
| Uygulanmış ve paylaşılmış migration değiştirilmez | Düzeltme için yeni bir migration yazılır (örnek: `FixPaymentsTableNameAndEnumStorage`). |
| Elle eklenen SQL snapshot'ta yoktur | `migrationBuilder.Sql(...)` ile eklenenler, migration yeniden oluşturulursa kaybolur. |
| **Migration uygulanmadan önce okunur** | EF Core anlamsız ayarları (örneğin `int` sütuna `maxLength`) sessizce görmezden gelebilir. Sütun tipi değişiklikleri verinin anlamını korumaz; dolu tablolarda dönüşüm elle yazılmalıdır. |
| Bileşik index **soldan sağa** çalışır | Sütun sırası, hangi sorguların hızlanacağını belirler. |

### Migration geçmişi

| Migration | İçerik |
|---|---|
| `AddReferenceData` | `districts` (39 İstanbul ilçesi), `amenities` (6 olanak) |
| `AddIdentity` | `users`, `roles`, `user_roles`, `user_claims`, `user_logins`, `user_tokens`, `role_claims` |
| `AddFacilities` | `facilities`, `facility_amenities` |
| `AddPitches` | `pitches` |
| `AddReservations` | `btree_gist` eklentisi, `reservations`, exclusion constraint (elle SQL) |
| `AddPayments` | `payment` tablosu (hatalı ad ve enum saklama biçimiyle) |
| `FixPaymentsTableNameAndEnumStorage` | `payment` → `payments`, enum sütunları metne |
