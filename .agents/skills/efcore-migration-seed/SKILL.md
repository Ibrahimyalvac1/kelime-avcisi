---
name: efcore-migration-seed
description: Entity Framework Core Fluent API konfigürasyonları, migration yönetimi ve 5 harfli Türkçe kelime havuzu seed stratejisini tanımlar.
---

# EF Core Migration ve Seed Rehberi

Bu skill, **KelimeAvcisi** veritabanı şemasının sürdürülebilir biçimde yönetilmesi ve başlangıç kelime verilerinin yüklenmesi için kullanılır.

## 1. Fluent API Konfigürasyonları

- Data Annotations yerine `IEntityTypeConfiguration<T>` sınıfları (`DataAccess/Configurations/`) kullanılır.
- `Word` varlığı için `Text` alanı `5` karakter sabit uzunlukta, büyük harf normalize edilmiş (`tr-TR`) ve `Unique Index` ile tanımlanır.
- `GameSession` ve `Guess` arasındaki bire-çok ilişki ve silme davranışları (`DeleteBehavior`) açıkça belirtilir.

## 2. Migration İş Akışı

- Migration'lar her zaman `DataAccess` projesinde tutulur:
  `dotnet ef migrations add <AnlamliIsim> --project src/KelimeAvcisi.DataAccess --startup-project src/KelimeAvcisi.API`
- Oluşturulan migration dosyası uygulanmadan önce `Up()` ve `Down()` metotları gözden geçirilir; istenmeyen tablo/sütun silmeleri engellenir.

## 3. Türkçe 5 Harfli Kelime Seed Stratejisi

- Seed verileri idempotent olmalıdır (aynı veri tekrar eklenmemelidir).
- Tüm seed kelimeleri tam olarak 5 harften oluşmalı, boşluk/noktalama içermemeli ve `CultureInfo("tr-TR")` ile büyük harfe dönüştürülmüş olmalıdır.
- Hedef kelime havuzu (oyunda sorulabilecek kelimeler) ile geçerli tahmin sözlüğü ayrımı gerekiyorsa `IsTargetWord` gibi bir bayrakla desteklenir.
