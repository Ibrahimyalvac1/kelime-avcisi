using System.Globalization;
using KelimeAvcisi.Business.Exceptions;
using KelimeAvcisi.Business.Services.Interfaces;
using KelimeAvcisi.Entity.Constants;

namespace KelimeAvcisi.Business.Services.Implementations;

/// <summary>
/// İki aşamalı (two-pass) Wordle harf değerlendirme motoru (G: Doğru Yer, Y: Yanlış Yer, B: Yok).
/// </summary>
public class WordEvaluator : IWordEvaluator
{
    private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo(GameConstants.CultureName);
    private static readonly HashSet<char> ValidLetters = new(GameConstants.ValidTurkishLetters);

    public string NormalizeAndValidate(string word)
    {
        if (string.IsNullOrWhiteSpace(word))
        {
            throw new BusinessValidationException("Kelime boş olamaz.");
        }

        var normalized = word.Trim().ToUpper(TurkishCulture);

        if (normalized.Length != GameConstants.WordLength)
        {
            throw new BusinessValidationException($"Kelime tam olarak {GameConstants.WordLength} harf olmalıdır.");
        }

        foreach (var ch in normalized)
        {
            if (!ValidLetters.Contains(ch))
            {
                throw new BusinessValidationException("Kelime yalnızca geçerli Türkçe harflerden oluşmalıdır.");
            }
        }

        return normalized;
    }

    public string Evaluate(string targetWord, string guessWord)
    {
        var target = NormalizeAndValidate(targetWord);
        var guess = NormalizeAndValidate(guessWord);

        var result = new char[GameConstants.WordLength];
        var remainingCounts = new Dictionary<char, int>();

        // 1. Geçiş: Tam eşleşenleri ('G') işaretle ve kalan hedef harfleri say
        for (var i = 0; i < GameConstants.WordLength; i++)
        {
            if (guess[i] == target[i])
            {
                result[i] = 'G';
            }
            else
            {
                remainingCounts[target[i]] = remainingCounts.GetValueOrDefault(target[i]) + 1;
            }
        }

        // 2. Geçiş: Yanlış yer ('Y') ve yok ('B') durumlarını belirle
        for (var i = 0; i < GameConstants.WordLength; i++)
        {
            if (result[i] == 'G')
            {
                continue;
            }

            if (remainingCounts.TryGetValue(guess[i], out var count) && count > 0)
            {
                result[i] = 'Y';
                remainingCounts[guess[i]] = count - 1;
            }
            else
            {
                result[i] = 'B';
            }
        }

        return new string(result);
    }
}
