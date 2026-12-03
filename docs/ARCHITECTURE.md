# Pitchly – Mimari

Bu belge Pitchly'nin genel mimarisini, veritabanı yapısını, kullanılan NuGet paketlerini ve klasör düzenini anlatır. Proje ilerledikçe güncellenir.

Tablo ve alan bazında kararların ayrıntılı gerekçeleri için: [DATA_MODEL.md](DATA_MODEL.md)

> **Durum işaretleri:** ✅ mevcut · ⏳ planlanan

---

## 1. Büyük resim: Bir istek sistemde nasıl yol alır?

Bir kullanıcı "Kadıköy'deki sahaları göster" dediğinde istek şu katmanlardan geçer:

```
Kullanıcı (tarayıcı / React arayüzü)
   │  HTTP isteği:  GET /facilities?districtId=23
   ▼
Kestrel                    → uygulamanın içindeki web sunucusu; portu dinler
   ▼
Middleware hattı           → "ara katmanlar": her istek sırayla buradan geçer
   (HTTPS yönlendirme → kimlik doğrulama → yetkilendirme)
   ▼
Controller (denetleyici)   → isteği karşılayan sınıf; "hangi URL, hangi metod"
   ▼
Service (servis)           → iş mantığı: "iptal süresi geçti mi?", "slot boş mu?"
   ▼
DbContext (EF Core)        → C# sorgusunu SQL'e çevirir
   ▼
PostgreSQL                 → veriyi saklar, kuralları (constraint) korur
```

Cevap aynı yolu tersinden izleyerek kullanıcıya döner.

**Neden bu kadar katman var?** Her katmanın tek bir sorumluluğu olsun diye. Controller HTTP'yi bilir ama iş kuralını bilmez. Servis iş kuralını bilir ama HTTP'yi bilmez. DbContext veritabanını bilir ama ikisini de bilmez. Bir kural değiştiğinde nereye bakılacağı bellidir ve her katman ayrı ayrı test edilebilir. Bu prensibin adı **sorumlulukların ayrılması** (separation of concerns).

---

## 2. Veritabanı

### Hedef şema (MVP)

```mermaid
erDiagram
  USERS ||--o{ FACILITIES : "sahibidir"
  DISTRICTS ||--o{ FACILITIES : "icinde"
  FACILITIES ||--o{ FACILITY_AMENITIES : "sunar"
  AMENITIES ||--o{ FACILITY_AMENITIES : "bulunur"
  FACILITIES ||--o{ PITCHES : "barindirir"
  PITCHES ||--o{ RESERVATIONS : "kiralanir"
  USERS ||--o{ RESERVATIONS : "yapar"
  RESERVATIONS ||--o{ PAYMENTS : "odenir"
  USERS {
    uuid id PK
    string full_name
    string email
    string password_hash
  }
  DISTRICTS {
    int id PK
    string name
  }
  AMENITIES {
    int id PK
    string name
  }
  FACILITIES {
    uuid id PK
    uuid owner_id FK
    int district_id FK
    string name
    decimal deposit_amount
    int booking_window_days
    int cancellation_deadline_hours
  }
  FACILITY_AMENITIES {
    uuid facility_id FK
    int amenity_id FK
  }
  PITCHES {
    uuid id PK
    uuid facility_id FK
    string name
    decimal hourly_price
    time open_time
    time close_time
  }
  RESERVATIONS {
    uuid id PK
    uuid pitch_id FK
    uuid user_id FK
    timestamptz starts_at
    timestamptz ends_at
    string status
    decimal total_price
    timestamptz hold_expires_at
  }
  PAYMENTS {
    uuid id PK
    uuid reservation_id FK
    decimal amount
    string type
    string status
  }
```

### İlişki türleri

| İlişki | Türkçesi | Örnek |
|---|---|---|
| One-to-many | **Bire-çok** | Bir tesisin çok sahası olur; her saha tek bir tesise aittir. |
| Many-to-many | **Çoka-çok** | Bir tesis birçok olanak sunar; bir olanak birçok tesiste bulunur. İlişkisel veritabanı bunu doğrudan tutamaz; araya `facility_amenities` gibi bir **ara tablo** (junction table) girer. |

### Tablolar

| Tablo | Ne tutar | Durum |
|---|---|---|
| `districts` (ilçeler) | İstanbul'un 39 ilçesi (seed) | ✅ |
| `amenities` (olanaklar) | Duş, otopark vb. (seed) | ✅ |
| `users` (kullanıcılar) | Hesaplar ve şifre hash'leri. ASP.NET Core Identity oluşturur. | ✅ |
| `roles`, `user_roles` | Roller (Player, Owner, Admin) ve hangi kullanıcının hangi rolde olduğu (çoka-çok) | ✅ |
| `user_claims`, `role_claims`, `user_logins`, `user_tokens` | Identity'nin ek tabloları: izinler, dış giriş sağlayıcıları, geçici kodlar. MVP'de boş kalabilir. | ✅ |
| `facilities` (tesisler) | İşletme bilgisi, kapora ve iptal kuralları | ✅ |
| `facility_amenities` | Hangi tesiste hangi olanak var | ✅ |
| `pitches` (sahalar) | Saat ücreti, çalışma saatleri | ⏳ |
| `reservations` (rezervasyonlar) | Kim, hangi sahayı, ne zaman, hangi durumda kiraladı | ✅ |
| `payments` (ödemeler) | Para hareketleri: ödeme ve iade | ✅ |

### Sütun etiketleri

- **PK (Primary Key, birincil anahtar):** Her satırı benzersiz tanımlayan kimlik.
- **FK (Foreign Key, yabancı anahtar):** Başka bir tablonun birincil anahtarını gösteren sütun. Örneğin `pitches.facility_id`, "bu saha hangi tesise ait" sorusunun cevabıdır. Veritabanı, var olmayan bir tesise bağlı saha eklenmesine izin vermez. Bu kurala **referans bütünlüğü** denir.

### Temel tasarım kararları

- **ID tipleri:** İş verisinde (tesis, saha, rezervasyon, ödeme, kullanıcı) **Guid (UUIDv7)**; referans verisinde (ilçe, olanak) **int**.
- **Çift rezervasyon koruması:** PostgreSQL **exclusion constraint** (`ex_reservations_no_overlap`). Aynı sahada, durumu `PendingPayment` veya `Confirmed` olan iki rezervasyonun zaman aralıkları kesişemez. Aralıklar `[)` (başlangıç dahil, bitiş hariç) olduğu için arka arkaya rezervasyonlar (20:00-21:00 ve 21:00-22:00) çakışmış sayılmaz. Asıl amaç, iki kullanıcının aynı slotu aynı anda almasını (race condition) veritabanı seviyesinde engellemek. `btree_gist` eklentisi gerektirir.
  > ⚠️ **Elle eklenmiş SQL:** Bu kısıt EF Core Fluent API ile yazılamadığı için `AddReservations` migration'ında `migrationBuilder.Sql(...)` ile eklenmiştir ve EF Core snapshot'ında **yer almaz.** Bu migration silinip yeniden oluşturulursa SQL bloğu tekrar eklenmelidir.
- **Aynı anda tek ödeme bekleyen rezervasyon:** `ux_reservations_user_pending_hold` kısmi unique index'i, bir kullanıcının aynı anda yalnızca bir `PendingPayment` rezervasyonu olmasını sağlar.
- **Zaman:** Rezervasyon zamanları **UTC** olarak `timestamptz` tipinde saklanır; kullanıcıya İstanbul saatiyle gösterilir.
- **Fiyat snapshot'ı:** Rezervasyon anındaki fiyat ve kapora, rezervasyona kopyalanır. Sonradan fiyat değişse bile geçmiş rezervasyonlar etkilenmez.
- **Silme yerine pasifleştirme:** Tesis ve sahalar silinmez, `is_active = false` yapılır. Rezervasyonlar silinmez, durumları değişir.
- **Identity tablo adları:** Identity tablo adlarını kendisi belirlediği için (`AspNetUsers` vb.) naming convention paketi bunları çevirmez. `PitchlyDbContext.OnModelCreating` içinde `base.OnModelCreating`'den **sonra** `ToTable(...)` ile `snake_case` adlar verilir.
- **Para kayıtları:** `payments` tablosunda tutar ve tür asla değişmez; durum yalnızca `Pending`'den bir kez `Succeeded` veya `Failed` olur. İade, ödemeyi değiştirmek yerine `Type = Refund` olan ayrı bir satırdır.
- **Idempotency:** `(provider, provider_reference)` üzerindeki unique index, ödeme sağlayıcısından aynı bildirim (webhook) iki kez gelse bile aynı işlemin iki kez kaydedilmesini engeller. PostgreSQL'de unique index'ler `NULL` değerleri birbirine eşit saymaz; bu yüzden henüz referansı olmayan ödemeler birbirini engellemez.
- **Enum'lar:** Veritabanında sayı yerine metin olarak (`HasConversion<string>()`) saklanır. SQL'de okunaklıdır ve enum'a değer eklendiğinde mevcut kayıtların anlamı kaymaz.

---

## 3. NuGet paketleri

ASP.NET Core'un kendisi (Kestrel, middleware, Dependency Injection, konfigürasyon) bir NuGet paketi değildir; `.csproj`'daki `Sdk="Microsoft.NET.Sdk.Web"` satırı sayesinde paylaşımlı framework olarak gelir. Aşağıdakiler bunun **üstüne** eklenen paketlerdir.

| Paket | Ne işe yarar | Olmasaydı |
|---|---|---|
| **Microsoft.AspNetCore.OpenApi** | API'nin makine tarafından okunabilir dokümanını üretir (`/openapi/v1.json`). | API çalışırdı ama otomatik bir endpoint belgesi olmaz, Scalar gibi test arayüzleri kurulamazdı. |
| **Npgsql.EntityFrameworkCore.PostgreSQL** | **Sağlayıcı** (provider): EF Core'un PostgreSQL ile konuşmasını sağlar, LINQ'u PostgreSQL SQL'ine çevirir. EF Core çekirdeğini ve `Npgsql` sürücüsünü de beraberinde getirir. | `UseNpgsql` olmazdı; EF Core veritabanına bağlanamazdı. |
| **Microsoft.EntityFrameworkCore.Design** | **Tasarım zamanı** araçları: `dotnet ef migrations add` komutunun modeli okuyup migration üretmesi için. Uygulama çalışırken kullanılmaz. | Uygulama çalışırdı ama migration komutları hata verirdi. |
| **Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore** | `AddDbContextCheck`: `/health` adresinin veritabanına gerçekten bağlanılabildiğini kontrol etmesini sağlar. | `/health` sadece "uygulama ayakta" diyebilirdi, veritabanı çökmüş olsa bile. |
| **EFCore.NamingConventions** | C#'taki `PascalCase` isimleri veritabanında `snake_case`'e çevirir. | Tablolar `"Districts"`, sütunlar `"Name"` olurdu; SQL'de her seferinde tırnak gerekirdi. |
| **Microsoft.AspNetCore.Identity.EntityFrameworkCore** | Identity'nin kullanıcı, rol ve şifre hash'i verilerini EF Core üzerinden saklar. | Kullanıcı tablosu, şifre hash'leme, hesap kilitleme ve roller sıfırdan yazılmak zorunda kalırdı. Bu ciddi bir güvenlik riski olurdu. |

**Araç (paket değil):** **dotnet-ef**. `migrations add` ve `database update` gibi komutları sağlar. Sürümü `dotnet-tools.json` içinde sabitlenmiştir; repoyu klonlayan herkes `dotnet tool restore` ile aynı sürümü kurar.

**Sürüm kuralı:** Proje `net10.0` hedefler. Bu yüzden EF Core ve ASP.NET Core paketlerinin **10.x** sürümleri kullanılır. NuGet'in "Updates" sekmesinde görünen 11.x sürümlerine geçilmez.

---

## 4. Klasör yapısı

```
Pitchly/                                 ← solution kökü
│
├── .env                       Docker'ın okuduğu gizli değerler (repoda yok)
├── .env.example               .env şablonu; hangi değişkenlerin gerektiğini gösterir
├── .gitattributes             Satır sonu kuralları (LF/CRLF)
├── .gitignore                 Repoya girmeyecek dosyalar
├── compose.yml                PostgreSQL container tanımı
├── dotnet-tools.json          dotnet-ef aracının sabitlenmiş sürümü
├── Pitchly.slnx               Solution: projeleri bir arada tutan kap
├── docs/                      Proje belgeleri
│
└── Pitchly.Api/                         ← Web API projesi
    ├── Controllers/           HTTP isteklerini karşılayan sınıflar
    ├── Data/                  Veritabanıyla ilgili her şey
    │   ├── Configurations/    Fluent API: entity → tablo kuralları
    │   ├── Migrations/        Şema değişikliği geçmişi (EF Core üretir, elle düzenlenmez)
    │   └── PitchlyDbContext.cs   Veritabanı oturumu ve tablo listesi (DbSet)
    ├── Entities/              Tablolara karşılık gelen C# sınıfları (varlıklar)
    ├── Properties/
    │   └── launchSettings.json   Sadece lokal çalıştırma profilleri (portlar, ortam)
    ├── appsettings.json       Ortak ayarlar
    ├── appsettings.Development.json   Geliştirme ortamına özel ayarlar
    ├── Pitchly.Api.csproj     Proje dosyası: hedef framework, paketler
    ├── Pitchly.Api.http       Elle test istekleri
    └── Program.cs             Giriş noktası: servis kayıtları + middleware hattı
```

**Repo dışında duran dosya:** Lokal connection string, User Secrets içinde tutulur: `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`. Bu dosya şifrelenmez; amacı gizli bilgiyi repodan uzak tutmaktır.

**Planlanan klasörler:**

| Klasör | Ne tutacak |
|---|---|
| `Services/` | İş mantığı: rezervasyon kuralları, slot hesaplama, iptal ve iade |
| `Contracts/` | DTO'lar (veri transfer nesneleri): API'nin aldığı ve verdiği veri şekilleri. Entity'ler dışarıya doğrudan açılmaz. |
| `Pitchly.Api.Tests/` | Ayrı test projesi |

---

## 5. Sözlük

| Terim | Türkçesi | Açıklama |
|---|---|---|
| Endpoint | Uç nokta | Bir URL + HTTP metodu çifti: `GET /health` |
| Middleware | Ara katman | Her isteğin sırayla geçtiği işlem halkası |
| Dependency Injection (DI) | Bağımlılık enjeksiyonu | Bir sınıfın ihtiyaç duyduğu nesneleri dışarıdan alması |
| Service lifetime | Servis ömrü | Singleton (tek), Scoped (istek başına), Transient (her seferinde yeni) |
| ORM | Nesne-ilişkisel eşleyici | C# sınıflarını tablolara çeviren araç (EF Core) |
| Entity | Varlık | Bir tabloya karşılık gelen C# sınıfı |
| DbContext / DbSet | Veritabanı oturumu / tablo | Sorguların yazıldığı nesne / tek bir tablo |
| Migration | Şema değişikliği | Veritabanı yapısındaki bir değişikliğin kod olarak kaydı |
| Seed | Başlangıç verisi | Tabloya ilk baştan konan sabit veri |
| Constraint | Kısıt | Veritabanının zorla uyguladığı kural (unique, foreign key, exclusion) |
| Index | Dizin | Aramayı hızlandıran yapı; unique olanı tekrarı da engeller |
| Connection string | Bağlantı dizesi | Veritabanı adresi + kullanıcı + şifre |
| Provider | Sağlayıcı | EF Core'un belirli bir veritabanıyla konuşan parçası |
| Identity | Kimlik sistemi | ASP.NET'in hazır kullanıcı ve rol altyapısı |
| JWT | Kimlik belirteci | Giriş yapan kullanıcıya verilen imzalı "kimlik kartı" |
| DTO | Veri transfer nesnesi | API'nin dış dünyayla alışveriş ettiği veri şekli |
