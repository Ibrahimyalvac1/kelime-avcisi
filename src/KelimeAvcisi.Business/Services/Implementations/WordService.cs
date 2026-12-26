using KelimeAvcisi.Business.DTOs.Words;
using KelimeAvcisi.Business.Exceptions;
using KelimeAvcisi.Business.Services.Interfaces;
using KelimeAvcisi.DataAccess.Repositories;
using KelimeAvcisi.Entity.Entities;

namespace KelimeAvcisi.Business.Services.Implementations;

public class WordService : IWordService
{
    private readonly IGenericRepository<Word> _wordRepository;
    private readonly IGenericRepository<GameSession> _sessionRepository;
    private readonly IWordEvaluator _wordEvaluator;

    public WordService(
        IGenericRepository<Word> wordRepository,
        IGenericRepository<GameSession> sessionRepository,
        IWordEvaluator wordEvaluator)
    {
        _wordRepository = wordRepository;
        _sessionRepository = sessionRepository;
        _wordEvaluator = wordEvaluator;
    }

    public async Task<IReadOnlyList<WordDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var words = await _wordRepository.GetAllAsync(cancellationToken);
        return words
            .OrderBy(w => w.Text)
            .Select(w => new WordDto
            {
                Id = w.Id,
                Text = w.Text,
                Difficulty = w.Difficulty,
                IsActive = w.IsActive
            })
            .ToList();
    }

    public async Task<WordDto> CreateAsync(CreateWordRequestDto request, CancellationToken cancellationToken = default)
    {
        var normalized = _wordEvaluator.NormalizeAndValidate(request.Text);

        var exists = await _wordRepository.AnyAsync(w => w.Text == normalized, cancellationToken);
        if (exists)
        {
            throw new ConflictException($"'{normalized}' kelimesi zaten kayıtlı.");
        }

        var word = new Word
        {
            Text = normalized,
            Difficulty = request.Difficulty,
            IsActive = true
        };

        await _wordRepository.AddAsync(word, cancellationToken);
        await _wordRepository.SaveChangesAsync(cancellationToken);

        return new WordDto
        {
            Id = word.Id,
            Text = word.Text,
            Difficulty = word.Difficulty,
            IsActive = word.IsActive
        };
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var word = await _wordRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Silinecek kelime bulunamadı.");

        var hasSessions = await _sessionRepository.AnyAsync(gs => gs.WordId == id, cancellationToken);
        if (hasSessions)
        {
            throw new ConflictException("Bu kelime geçmiş oyun oturumlarında kullanıldığı için silinemez.");
        }

        _wordRepository.Remove(word);
        await _wordRepository.SaveChangesAsync(cancellationToken);
    }
}
