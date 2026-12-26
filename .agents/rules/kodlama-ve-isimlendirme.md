# Kodlama ve İsimlendirme Kuralları

1. **Katman Sınırları**:
   - Bağımlılık yönü her zaman `API -> Business -> DataAccess -> Entity` şeklinde tek yönlüdür. Tersine veya katman atlayan referanslar yasaktır.
   - İş mantığı `Business` katmanında yaşar; `Controller` sınıfları yalnızca HTTP isteğini alır, servisi çağırır ve uygun `ActionResult` döndürür.
2. **İsimlendirme Standartları**:
   - C# sınıfları, metotları, enum'ları ve public özellikleri `PascalCase`; yerel değişkenler ve parametreler `camelCase`; arayüzler `I` ön ekiyle (`IGameService`, `IWordRepository`) isimlendirilir.
   - Asenkron metotlar `Async` son ekiyle biter ve `CancellationToken` parametresini destekler.
   - DTO'lar amaçlarına göre `Request`/`Response` veya `Dto` son eki alır (`GuessRequestDto`, `GameStateResponseDto`).
3. **Kod Kalitesi**:
   - Tekrarlanan mantık ortak yardımcı metotlara taşınır.
   - Sihirli sayılar (ör. `5` harf uzunluğu, `6` tahmin hakkı) merkezi sabitlerde (`GameConstants`) tutulur.
   - Türkçe karakter dönüşümlerinde `CultureInfo("tr-TR")` kullanılır.
