# AI Destekli Geliştirme ve Prompt Süreci (PROMPTS.md)

Bu belge, **Kelime Avcısı** projesinin Antigravity IDE üzerinde çoklu ajan (multi-agent) mimarisi, kural setleri, yeniden kullanılabilir yetenekler (skills) ve slash komutları kullanılarak nasıl geliştirildiğini ve canlıya alındığını belgeler.

---

## 1. Çoklu Ajan ve Kural Mimarisi

Proje geliştirme sürecinde standartları korumak için kök dizinde `AGENTS.md` ve `.agents/` klasörü altında modüler bir yapı kuruldu:

- **Ana Yönerge (`AGENTS.md`):** Proje mimarisi, N-Tier sınırları, DTO zorunluluğu, kodlama standartları ve Git commit kuralları tanımlandı.
- **Uzman Ajanlar (4 Rol + Yönetici):** Planlama/koordinasyon (`yonetici`), katmanlı backend geliştirme (`gelistirici`), mimari/veritabanı tasarımı (`mimar`), arayüz geliştirme (`tasarimci`) ve kod gözden geçirme/refaktör (`kod-duzenleyici`) rolleri ayrıştırıldı.
- **Kural Dosyaları (5 Kural):** Clean/N-Tier bağımlılık kuralları, gizli bilgi güvenliği (environment variables), hata yönetimi, Türkçe kelime/karakter normalizasyonu ve commit/issue standartları sabitlendi.
- **Skill Dosyaları (5 Skill):** Katmanlı C# servis/endpoint üretimi, EF Core migration/veritabanı yönetimi, xUnit test yazımı, frontend API entegrasyonu ve Docker/deploy kontrol iş akışları tekrar kullanılabilir hale getirildi.

---

## 2. Kullanılan Slash Komutları ve Prompt Örnekleri

Geliştirme aşamalarında aşağıdaki Antigravity slash komutları aktif olarak kullanıldı:

1. **`/plan` — Mimari ve Görev Planlama**
   - *Amaç:* Uygulama gereksinimlerini GitHub Issue başlıklarına bölmek ve katmanlı dosya yapısını kod yazmadan önce netleştirmek.
   - *Örnek Kullanım:* `/plan Kelime Avcısı için Clean/N-Tier ASP.NET Core API, Identity + JWT, 5 harfli tahmin motoru ve Vanilla JS frontend görev dağılımını çıkar.`

2. **`/agent` — Uzman Ajan Görevlendirme**
   - *Amaç:* Backend servisleri, veritabanı modelleri, xUnit testleri ve frontend ekranlarını ilgili rolün kurallarına bağlı kalarak üretmek.
   - *Örnek Kullanım:* `/agent gelistirici Oyun tahmin değerlendirme servisini (Doğru/Yanlış Yer/Yok kuralları ve tekrar eden harf kontrolü) ve xUnit testlerini yaz.`

3. **`/grill-me` — Mimari ve Güvenlik Sorgulaması**
   - *Amaç:* Tasarım kararlarındaki açıkları (ör. gizli anahtarların kodda kalması, CORS kısıtlamaları, tekrar eden harf algoritması ve canlı PostgreSQL geçişi) üretim öncesinde tespit etmek.
   - *Örnek Kullanım:* `/grill-me Canlı deploy öncesi Dockerfile, PostgreSQL bağlantısı, JWT yapılandırması ve CORS politikasını kritik hatalara karşı sorgula.`

4. **Test ve Canlı Yayın (Deployment) Promptları**
   - *Amaç:* `Dockerfile`, PostgreSQL provider geçişi ve `/health` uç noktasının eklenmesi.
   - *Örnek Kullanım:* `Projeyi Render üzerinde Docker ile yayınlamak için çok aşamalı Dockerfile, PostgreSQL desteği ve /health kontrol uç noktasını ekle; tüm gizli verileri ortam değişkenlerinden oku.`

---

## 3. Manuel Müdahaleler ve Karşılaşılan Sorunların Çözümü

AI destekli geliştirme sırasında üretilen yapıların canlı ortamda sorunsuz çalışması için yapılan başlıca manuel kontroller ve müdahaleler:

1. **Veritabanı ve Gizli Bilgilerin Ayrıştırılması:** `DATABASE_URL`, `Jwt__SecretKey`, `Seed__AdminPassword`, `Seed__UserPassword` ve `Cors__AllowedOrigins__0` değerleri kaynak kodundan çıkarılıp Render Environment Variables paneline çift alt çizgi (`__`) standardıyla manuel olarak tanımlandı.
2. **GitHub – Render Uygulama Bağlantısı:** GitHub App zaten yüklü uyarısı üzerine Render panelinden mevcut depo bağlantısı doğrulandı ve `Ibrahimyalvac1/kelime-avcisi` deposu Docker servisi olarak yayına alındı.
3. **Canlı API Bağlantısının Frontend'e İşlenmesi:** Render üzerinde `https://kelime-avcisi-knic.onrender.com/health` uç noktası `"status": "healthy"` yanıtı verdikten sonra `frontend/js/config.js` dosyasındaki `API_BASE_URL` değeri yerel `localhost` adresinden canlı Render adresine güncellenip GitHub'a gönderildi.
4. **Vercel Kök Dizin Yapılandırması:** Monorepo yapısında yalnızca istemci dosyalarının yayınlanması için Vercel ayarlarında **Root Directory** manuel olarak `frontend` seçildi ve uygulama `https://kelime-avcisi-frontend.vercel.app` adresinde yayınlandı.
5. **Canlı CORS Eşleştirmesi:** Tarayıcı CORS politikasının hata vermemesi için Render ortam değişkenlerindeki `Cors__AllowedOrigins__0` değeri sondaki `/` işareti olmadan `https://kelime-avcisi-frontend.vercel.app` olarak güncellendi ve uçtan uca giriş/tahmin akışı canlı ortamda doğrulandı.