using Microsoft.AspNetCore.Identity;

namespace KelimeAvcisi.Entity.Entities;

/// <summary>
/// Sistemdeki oyuncu ve yönetici kullanıcı varlığı.
/// </summary>
public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public int TotalScore { get; set; }
    public int GamesPlayed { get; set; }
    public int GamesWon { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
}
