# Kelime Avcısı

- **Canlı Uygulama (Frontend):** https://kelime-avcisi-frontend.vercel.app
- **Canlı API (Backend):** https://kelime-avcisi-knic.onrender.com
- **Canlı API / Swagger:** https://kelime-avcisi-knic.onrender.com/swagger
- **API Sağlık Kontrolü:** https://kelime-avcisi-knic.onrender.com/health
- **GitHub Deposu:** https://github.com/Ibrahimyalvac1/kelime-avcisi

Kelime Avcısı; ASP.NET Core tabanlı çok katmanlı (N-Tier / Clean Architecture) RESTful API, PostgreSQL veritabanı ve modern web arayüzüyle geliştirilmiş, kullanıcı hesaplı ve zorluk seviyeli 5 harfli kelime tahmin oyunudur.

---

## Tanıtım Videosu (60–90 Saniye)

> **Demo Video Linki:** _[https://youtu.be/FmBNbqAAhSg]_

---

## Temel Özellikler

- **Kimlik Doğrulama ve Yetkilendirme:** ASP.NET Core Identity ve JWT Bearer Token ile güvenli kayıt, giriş ve rol bazlı yönetim (`Admin`, `User`).
- **Oyun Mekaniği:** 5 harfli Türkçe kelimelerle zorluk seviyesine göre oyun başlatma, 6 deneme hakkı ve harf bazlı renkli geri bildirim (Doğru Yer / Yanlış Yer / Kelimede Yok).
- **Kalıcı Veri ve İstatistik:** Tüm oyun oturumları, tahmin geçmişi ve kullanıcı istatistikleri canlı PostgreSQL veritabanında saklanır.
- **Katmanlı Mimari ve Test:** DTO ayrımı, bağımlılık enjeksiyonu (DI), global hata yönetimi ve xUnit birim testleri.
- **Canlı Yayın Mimarisi:** Dockerize edilmiş .NET API (Render), yönetilen PostgreSQL (Render), statik frontend dağıtımı (Vercel) ve yapılandırılmış CORS politikası.

---

## Teknoloji Yığını

| Katman | Teknolojiler |
| :--- | :--- |
| **Backend** | C#, ASP.NET Core Web API, Entity Framework Core, ASP.NET Core Identity, JWT |
| **Veritabanı** | PostgreSQL (Production - Render) |
| **Frontend** | HTML5, CSS3, Vanilla JavaScript (`fetch` API) |
| **Test** | xUnit |
| **DevOps & Yayın** | Docker, Render (Web Service & PostgreSQL), Vercel, GitHub |
| **AI İş Akışı** | Antigravity IDE, `AGENTS.md`, özel ajanlar, kurallar ve skill tanımları |

---

## Veritabanı ER Diyagramı

> Diyagramın ayrı dokümantasyon dosyası için bkz: [`docs/er-diagram.md`](./docs/er-diagram.md)

```mermaid
erDiagram
    USERS ||--o{ GAME_SESSIONS : plays
    WORDS ||--o{ GAME_SESSIONS : target_word
    GAME_SESSIONS ||--o{ GUESSES : contains

    USERS {
        string Id PK
        string UserName
        string Email
        string PasswordHash
        datetime CreatedAtUtc
    }

    WORDS {
        int Id PK
        string Text
        string Difficulty
        bool IsActive
    }

    GAME_SESSIONS {
        int Id PK
        string UserId FK
        int WordId FK
        string Status
        int AttemptCount
        datetime StartedAtUtc
        datetime CompletedAtUtc
    }

    GUESSES {
        int Id PK
        int GameSessionId FK
        string GuessedWord
        string ResultPattern
        int AttemptNumber
        datetime CreatedAtUtc
    }
```

---

## Proje Klasör Yapısı

```text
kelime-avcisi/
├── .agents/          # Çoklu ajan tanımları, kurallar ve skill dosyaları
├── assets/           # Görseller ve tanıtım medyaları
├── docs/             # Mimari notlar ve teknik dokümantasyon
├── frontend/         # HTML, CSS ve JS istemci uygulaması (Vercel kök dizini)
├── src/              # Katmanlı ASP.NET Core API ve çekirdek projeler
├── tests/            # xUnit birim test projeleri
├── AGENTS.md         # Proje ana ajan yönergesi
├── Dockerfile        # Render canlı yayını için çok aşamalı Docker yapılandırması
├── LICENSE           # MIT Lisansı
├── PROMPTS.md        # AI destekli geliştirme ve prompt süreci dokümantasyonu
└── README.md         # Proje ana dokümantasyonu
```

---

## Yerel Kurulum ve Çalıştırma

### Gereksinimler
- .NET SDK 8.0+
- PostgreSQL (veya yerel yapılandırılmış veritabanı)
- Git

### 1. Depoyu Klonlayın
```bash
git clone [https://github.com/Ibrahimyalvac1/kelime-avcisi.git](https://github.com/Ibrahimyalvac1/kelime-avcisi.git)
cd kelime-avcisi
```

### 2. Ortam Değişkenlerini Yapılandırın
Canlı veya yerel ortamda aşağıdaki anahtarlar kullanılır:

| Değişken | Açıklama |
| :--- | :--- |
| `DATABASE_URL` | PostgreSQL bağlantı adresi |
| `Jwt__SecretKey` | JWT imzalama anahtarı (en az 32 karakter) |
| `Seed__AdminPassword` | Başlangıç yönetici hesabı parolası |
| `Seed__UserPassword` | Başlangıç standart kullanıcı parolası |
| `Cors__AllowedOrigins__0` | İzin verilen frontend adresi (`https://kelime-avcisi-frontend.vercel.app`) |

### 3. Backend'i Başlatın ve Testleri Çalıştırın
```bash
dotnet restore
dotnet test
dotnet run --project src/KelimeAvcisi.API
```

### 4. Frontend'i Çalıştırın
`frontend/js/config.js` dosyasındaki `API_BASE_URL` değerini yerel API adresinize göre kontrol edip `frontend/index.html` dosyasını bir yerel sunucu (ör. Live Server) ile açın.

> **Not:** Canlı ortamda Render ücretsiz planı 15 dakika hareketsizlik sonrası uyku moduna geçer. İlk istek yaklaşık 30–50 saniye sürebilir; sonrasında API anında yanıt verir.

---

## Ekran Görüntüleri

| Masaüstü Görünümü | Mobil (Responsive) Görünümü |
| :---: | :---: |
| ![Masaüstü Görünümü](./assets/masaüstü.png) | ![Mobil Görünümü](./assets/mobil.png) |

---

## Yapay Zeka Kullanım Beyanı

Bu proje, Antigravity IDE üzerinde kurulan çoklu ajan (`AGENTS.md`, uzman ajanlar, kural ve skill dosyaları) iş akışı ile yapay zeka destekli olarak geliştirilmiştir. Mimari tasarım, veritabanı bağlantıları, güvenlik/CORS yapılandırması, canlı yayın (Render ve Vercel) süreçleri ve test adımları tarafımca incelenmiş, doğrulanmış ve gerekli yerlerde manuel olarak düzenlenmiştir.


## Lisans

Bu proje **MIT Lisansı** ile lisanslanmıştır. Detaylar için `LICENSE` dosyasına bakabilirsiniz.