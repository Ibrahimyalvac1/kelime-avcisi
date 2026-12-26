namespace KelimeAvcisi.Entity.Entities;

/// <summary>
/// Oyun oturumu içindeki tek bir 5 harfli tahmin ve G/Y/B sonuç kodu.
/// </summary>
public class Guess
{
    public int Id { get; set; }
    public Guid GameSessionId { get; set; }
    public GameSession GameSession { get; set; } = null!;

    public string GuessText { get; set; } = string.Empty;
    public string ResultCode { get; set; } = string.Empty;
    public int AttemptNumber { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
