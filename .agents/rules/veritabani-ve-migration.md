# Veritabanı ve Migration Kuralları

1. **Fluent API Önceliği**:
   - Tablo, sütun, uzunluk, indeks ve ilişki tanımları varlık sınıflarını kirletmemek için `DataAccess/Configurations/` altında `IEntityTypeConfiguration<T>` sınıflarında yapılır.
2. **Migration Disiplini**:
   - Şema değişiklikleri elle veritabanına uygulanmaz; her değişiklik için `dotnet ef migrations add` ile migration üretilir.
   - Migration dosyaları üretildikten sonra mutlaka incelenir ve `dotnet ef database update` ile doğrulanır.
3. **Sorgu ve Performans**:
   - Salt okunur listeleme ve doğrulama sorgularında `.AsNoTracking()` kullanılır.
   - N+1 sorgu probleminden kaçınmak için gerekli ilişkiler `.Include()` veya projeksiyon (`Select`) ile çekilir.
4. **Seed Verisi**:
   - 5 harfli Türkçe kelime seed işlemi tekrar çalıştırılabilir (idempotent) olmalıdır; veritabanında zaten var olan kelimeler yeniden eklenmez.
