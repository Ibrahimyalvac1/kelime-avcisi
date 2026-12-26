# Hata Yönetimi ve Doğrulama Kuralları

1. **Global Exception Handling**:
   - Beklenmeyen hatalar `Controller` içinde `try-catch` bloklarıyla tekrarlanmaz; merkezi bir `ExceptionHandlingMiddleware` (veya `IExceptionHandler`) üzerinden `ProblemDetails` (RFC 7807) formatında standart JSON yanıtı döndürülür.
   - Üretim ortamında istemciye stack trace veya iç sistem detayları sızdırılmaz.
2. **Giriş Doğrulama (Validation)**:
   - İstek DTO'ları Data Annotations veya FluentValidation ile doğrulanır.
   - Oyun motoru seviyesinde ek iş kuralları doğrulanır: tahmin tam 5 harf olmalı, yalnızca geçerli Türkçe harfler içermeli, sözlükte bulunmalı ve ilgili oturum henüz tamamlanmamış olmalıdır.
3. **Standart HTTP Durum Kodları**:
   - Geçersiz giriş/iş kuralı ihlali: `400 Bad Request`
   - Kimlik doğrulama eksik/geçersiz: `401 Unauthorized`
   - Başka kullanıcının oturumuna erişim: `403 Forbidden`
   - Kayıt bulunamadı: `404 Not Found`
   - Çakışma (ör. kayıtlı e-posta): `409 Conflict`
