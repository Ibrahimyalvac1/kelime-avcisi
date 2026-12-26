using System.ComponentModel.DataAnnotations;
using KelimeAvcisi.Entity.Enums;

namespace KelimeAvcisi.Business.DTOs.Game;

public class StartGameRequestDto
{
    public DifficultyLevel? Difficulty { get; set; }
}

public class GuessRequestDto
{
    [Required(ErrorMessage = "Tahmin metni zorunludur.")]
    public string GuessText { get; set; } = string.Empty;
}

public class GuessDto
{
    public int AttemptNumber { get; set; }
    public string GuessText { get; set; } = string.Empty;
    public string ResultCode { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class GameSessionDto
{
    public Guid SessionId { get; set; }
    public GameStatus Status { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public int Score { get; set; }
    public int MaxAttempts { get; set; }
    public int RemainingAttempts { get; set; }
    public string? TargetWord { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public IReadOnlyList<GuessDto> Guesses { get; set; } = Array.Empty<GuessDto>();
}

public class GuessResultDto
{
    public Guid SessionId { get; set; }
    public GameStatus Status { get; set; }
    public int Score { get; set; }
    public int RemainingAttempts { get; set; }
    public GuessDto Guess { get; set; } = null!;
    public string? TargetWord { get; set; }
}
