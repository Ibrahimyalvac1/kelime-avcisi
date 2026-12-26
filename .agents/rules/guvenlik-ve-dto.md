# Güvenlik ve DTO Kuralları

1. **DTO Zorunluluğu**:
   - `Entity` sınıfları (`AppUser`, `Word`, `GameSession`, `Guess` vb.) asla API request veya response modeli olarak kullanılmaz.
   - Özellikle `TargetWord` (hedef kelime) bilgisi oyun devam ederken istemciye dönen DTO içinde kesinlikle yer almaz; yalnızca oyun bittiğinde (kazanma veya 6. tahmin sonunda kaybetme durumunda) paylaşılır.
2. **Gizli Bilgiler (Secrets)**:
   - JWT Signing Key, veritabanı bağlantı dizeleri ve harici API anahtarları kaynak koda veya git geçmişine yazılmaz. Geliştirme ortamında `User Secrets` veya `.gitignore` kapsamındaki yapılandırmalar kullanılır.
3. **Kimlik Doğrulama ve Sahiplik**:
   - Kimlik gerektiren tüm oyun ve profil endpoint'leri `[Authorize]` ile korunur.
   - Kullanıcı yalnızca kendi `GameSession` ve istatistik kayıtlarına erişebilir; servis katmanında `UserId` eşleşmesi doğrulanır.
4. **CORS ve HTTPS**:
   - Üretim ve geliştirme CORS politikaları yalnızca izin verilen ön yüz kökenlerine (origins) açık olacak şekilde yapılandırılır; `AllowAnyOrigin` ile `AllowCredentials` birlikte kullanılmaz.
