using KelimeAvcisi.Entity.Entities;

namespace KelimeAvcisi.DataAccess.Repositories;

/// <summary>
/// Oyun oturumu sorguları için özelleştirilmiş repository sözleşmesi.
/// </summary>
public interface IGameSessionRepository : IGenericRepository<GameSession>
{
    Task<GameSession?> GetWithDetailsAsync(Guid sessionId, CancellationToken cancellationToken = default);
}
