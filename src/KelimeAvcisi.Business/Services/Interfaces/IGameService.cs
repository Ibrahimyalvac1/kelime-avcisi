using KelimeAvcisi.Business.DTOs.Game;

namespace KelimeAvcisi.Business.Services.Interfaces;

public interface IGameService
{
    Task<GameSessionDto> StartGameAsync(string userId, StartGameRequestDto request, CancellationToken cancellationToken = default);
    Task<GameSessionDto> GetSessionAsync(string userId, Guid sessionId, CancellationToken cancellationToken = default);
    Task<GuessResultDto> SubmitGuessAsync(string userId, Guid sessionId, GuessRequestDto request, CancellationToken cancellationToken = default);
}
