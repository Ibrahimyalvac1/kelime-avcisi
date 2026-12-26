using KelimeAvcisi.Business.DTOs.Words;

namespace KelimeAvcisi.Business.Services.Interfaces;

public interface IWordService
{
    Task<IReadOnlyList<WordDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<WordDto> CreateAsync(CreateWordRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
