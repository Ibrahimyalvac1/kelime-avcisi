namespace KelimeAvcisi.Business.Services.Interfaces;

/// <summary>
/// 5 harfli Türkçe kelime normalizasyonu, doğrulama ve G/Y/B değerlendirme motoru.
/// </summary>
public interface IWordEvaluator
{
    string NormalizeAndValidate(string word);
    string Evaluate(string targetWord, string guessWord);
}
