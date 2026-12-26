---
name: identity-jwt-guvenlik
description: ASP.NET Core Identity, JWT Bearer token üretimi, doğrulama, rol/claim yönetimi ve güvenli API yetkilendirme pratiklerini tanımlar.
---

# Identity ve JWT Güvenlik Rehberi

Bu skill, **KelimeAvcisi** projesinde kullanıcı kaydı, girişi ve oyun oturumlarının yetkilendirilmesi için uygulanacak güvenlik adımlarını kapsar.

## 1. ASP.NET Core Identity Yapılandırması

- `AppUser` sınıfı `IdentityUser<Guid>` (veya `IdentityUser`) sınıfından türetilir.
- Şifre politikası: En az 8 karakter, büyük/küçük harf ve rakam zorunluluğu yapılandırılır.
- E-posta ve kullanıcı adı tekilliği (`RequireUniqueEmail = true`) aktif edilir.

## 2. JWT Bearer Token Yönetimi

- `JwtOptions` (Issuer, Audience, SecretKey, ExpirationMinutes) `appsettings.json` / User Secrets üzerinden `IOptions<JwtOptions>` ile okunur; kod içine asla sabit değer yazılmaz.
- Token içinde minimum gerekli claim'ler tutulur: `sub` (UserId), `email`, `unique_name` (UserName) ve roller.
- `TokenValidationParameters` ayarlarında `ValidateIssuer`, `ValidateAudience`, `ValidateLifetime`, `ValidateIssuerSigningKey` tümü `true` olmalı ve `ClockSkew = TimeSpan.Zero` (veya çok düşük tolerans) verilmelidir.

## 3. Yetkilendirme ve Sahiplik Kontrolü

- Oyun başlatma, tahmin gönderme ve kullanıcı istatistikleri endpoint'leri `[Authorize]` ile korunur.
- Kullanıcı bir `GameSession` kaydına erişirken `session.UserId == currentUserId` kontrolü `Business` katmanında mutlaka yapılır; yetkisiz erişimde `403 Forbidden` veya `404 Not Found` döndürülür.
