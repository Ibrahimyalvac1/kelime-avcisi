using KelimeAvcisi.Entity.Constants;
using KelimeAvcisi.Entity.Enums;

namespace KelimeAvcisi.Entity.Entities;

/// <summary>
/// Bir oyuncunun tek bir hedef kelime için yürüttüğü oyun oturumu.
/// </summary>
public class GameSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;

    public int WordId { get; set; }
    public Word Word { get; set; } = null!;

    public GameStatus Status { get; set; } = GameStatus.InProgress;
    public int Score { get; set; }
    public int MaxAttempts { get; set; } = GameConstants.MaxAttempts;
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }

    public ICollection<Guess> Guesses { get; set; } = new List<Guess>();
}
