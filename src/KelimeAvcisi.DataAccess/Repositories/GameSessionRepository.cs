using KelimeAvcisi.DataAccess.Context;
using KelimeAvcisi.Entity.Entities;
using Microsoft.EntityFrameworkCore;

namespace KelimeAvcisi.DataAccess.Repositories;

public class GameSessionRepository : GenericRepository<GameSession>, IGameSessionRepository
{
    public GameSessionRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<GameSession?> GetWithDetailsAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        return await Context.GameSessions
            .Include(gs => gs.Word)
            .Include(gs => gs.Guesses.OrderBy(g => g.AttemptNumber))
            .FirstOrDefaultAsync(gs => gs.Id == sessionId, cancellationToken);
    }
}
