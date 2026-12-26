using KelimeAvcisi.Entity.Enums;

namespace KelimeAvcisi.Entity.Entities;

/// <summary>
/// Oyunda hedef olarak seçilebilen 5 harfli Türkçe kelime varlığı.
/// </summary>
public class Word
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Medium;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
}
