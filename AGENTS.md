# KelimeAvcisi — Proje ve Çoklu Ajan Rehberi

**KelimeAvcisi**, Wordle tarzında geliştirilen 5 harfli Türkçe kelime tahmin oyunudur. Proje, **N-Tier (Çok Katmanlı)** mimari prensiplerine uygun olarak ASP.NET Core Web API arka ucu ve mobil öncelikli (mobile-first) responsive ön yüz ile tasarlanmıştır.

## 1. N-Tier Mimari Yapısı

Çözüm (`KelimeAvcisi.sln`) aşağıdaki katmanlardan oluşur:

1. **`KelimeAvcisi.Entity` (Varlık Katmanı)**
   - Veritabanı tablolarına karşılık gelen domain varlıkları (`AppUser`, `Word`, `GameSession`, `Guess`, vb.) ve enum tanımları.
   - Hiçbir alt katmana bağımlılığı yoktur.
2. **`KelimeAvcisi.DataAccess` (Veri Erişim Katmanı)**
   - Entity Framework Core `DbContext` (`AppDbContext`), `IdentityDbContext` entegrasyonu, `IRepository<T>` / `GenericRepository<T>`, Unit of Work ve EF Core konfigürasyonları (`IEntityTypeConfiguration<T>`).
   - Seed verileri (5 harfli Türkçe kelime havuzu) ve migration geçmişi burada yönetilir.
   - Yalnızca `Entity` katmanına bağımlıdır.
3. **`KelimeAvcisi.Business` (İş Mantığı Katmanı)**
   - Oyun motoru (5 harfli kelime doğrulama, harf durum hesaplama: Doğru Yer / Yanlış Yer / Yok, günlük/rastgele oyun oturumu yönetimi, istatistikler), kimlik doğrulama/JWT servisleri, DTO tanımları, doğrulama kuralları ve servis arayüzleri.
   - `Entity` ve `DataAccess` katmanlarına bağımlıdır.
4. **`KelimeAvcisi.API` (Sunum / Web API Katmanı)**
   - RESTful Controller'lar (`AuthController`, `GameController`, `LeaderboardController` vb.), Dependency Injection (DI) kayıtları, JWT Bearer kimlik doğrulama, Global Exception Handling middleware, CORS ve Swagger/OpenAPI yapılandırması.
   - `Business` katmanına bağımlıdır (Entity veya DataAccess varlıklarını doğrudan dışarı açmaz; yalnızca DTO kullanır).
5. **`KelimeAvcisi.Tests` (Test Katmanı)**
   - xUnit tabanlı birim ve entegrasyon testleri (özellikle kelime eşleştirme algoritması, tekrar eden harf kuralları ve servis testleri).
6. **Frontend (Responsive Web Arayüzü)**
   - Mobil öncelikli, erişilebilir, sanal klavye ve fiziksel klavye destekli, API ile haberleşen istemci arayüzü.

## 2. Temel `dotnet` Komutları

Geliştirme ve doğrulama süreçlerinde aşağıdaki komutlar kullanılır:

```powershell
# Çözümü derle
dotnet build

# Tüm testleri çalıştır
dotnet test

# Belirli bir test projesini detaylı çalıştır
dotnet test --verbosity normal

# API projesini çalıştır
dotnet run --project src/KelimeAvcisi.API

# EF Core Migration ekleme (DataAccess projesi üzerinden)
dotnet ef migrations add <MigrationAdi> --project src/KelimeAvcisi.DataAccess --startup-project src/KelimeAvcisi.API

# Veritabanını güncelleme
dotnet ef database update --project src/KelimeAvcisi.DataAccess --startup-project src/KelimeAvcisi.API
```

## 3. Çoklu Ajan Orkestrasyon Akışı

Projede görevler `.agents/agents/` altındaki uzman ajanlar arasında koordine edilir:

1. **Planlama ve Dağıtım (`kelime-orkestrator`)**: Kullanıcı talebini analiz eder, katmanlar arası bağımlılıkları gözeterek işi alt görevlere böler ve ilgili uzman ajanlara yönlendirir.
2. **Arka Uç Geliştirme (`api-mimari-uzmani`)**: `Entity`, `DataAccess`, `Business`, `API` ve `Tests` katmanlarını SOLID, Generic Repository, Identity/JWT ve EF Core kurallarına uygun şekilde geliştirir.
3. **Ön Yüz Geliştirme (`oyun-arayuz-uzmani`)**: API sözleşmelerine (DTO'lara) uyumlu, mobil öncelikli responsive Wordle tahtasını, sanal klavyeyi ve istemci durum yönetimini geliştirir.
4. **Kalite ve Güvenlik Denetimi (`kalite-denetci`)**: Salt okunur (read-only) çalışır; hiçbir dosyayı değiştirmez. Yapılan değişiklikleri DTO sızıntısı, SOLID ihlalleri, JWT/güvenlik açıkları ve test kapsamı açısından denetleyip raporlar.

## 4. Kurallar ve Yetenekler (Skills)

- Tüm ajanlar `.agents/rules/` altındaki proje kurallarına uymak zorundadır.
- Ajanlar kendi uzmanlık alanlarına giren görevlerde `.agents/skills/` altındaki ilgili `SKILL.md` yönergelerini takip eder.
