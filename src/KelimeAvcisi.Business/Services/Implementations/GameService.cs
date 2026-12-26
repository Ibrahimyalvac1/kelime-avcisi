using KelimeAvcisi.Business.DTOs.Game;
using KelimeAvcisi.Business.Exceptions;
using KelimeAvcisi.Business.Services.Interfaces;
using KelimeAvcisi.DataAccess.Repositories;
using KelimeAvcisi.Entity.Constants;
using KelimeAvcisi.Entity.Entities;
using KelimeAvcisi.Entity.Enums;
using Microsoft.AspNetCore.Identity;

namespace KelimeAvcisi.Business.Services.Implementations;

public class GameService : IGameService
{
    private readonly IGenericRepository<Word> _wordRepository;
    private readonly IGameSessionRepository _sessionRepository;
    private readonly IGenericRepository<Guess> _guessRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<AppUser> _userManager;
    private readonly IWordEvaluator _wordEvaluator;

    public GameService(
        IGenericRepository<Word> wordRepository,
        IGameSessionRepository sessionRepository,
        IGenericRepository<Guess> guessRepository,
        IUnitOfWork unitOfWork,
        UserManager<AppUser> userManager,
        IWordEvaluator wordEvaluator)
    {
        _wordRepository = wordRepository;
        _sessionRepository = sessionRepository;
        _guessRepository = guessRepository;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _wordEvaluator = wordEvaluator;
    }

    public async Task<GameSessionDto> StartGameAsync(
        string userId,
        StartGameRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var activeWords = await _wordRepository.FindAsync(
            w => w.IsActive && (!request.Difficulty.HasValue || w.Difficulty == request.Difficulty.Value),
            cancellationToken);

        if (activeWords.Count == 0)
        {
            throw new NotFoundException("Seçilen kriterlere uygun aktif kelime bulunamadı.");
        }

        var selectedWord = activeWords[Random.Shared.Next(activeWords.Count)];

        var session = new GameSession
        {
            UserId = userId,
            WordId = selectedWord.Id,
            Status = GameStatus.InProgress,
            MaxAttempts = GameConstants.MaxAttempts,
            Score = 0
        };

        await _sessionRepository.AddAsync(session, cancellationToken);
        await _sessionRepository.SaveChangesAsync(cancellationToken);

        return new GameSessionDto
        {
            SessionId = session.Id,
            Status = session.Status,
            Difficulty = selectedWord.Difficulty,
            Score = session.Score,
            MaxAttempts = session.MaxAttempts,
            RemainingAttempts = session.MaxAttempts,
            TargetWord = null,
            StartedAtUtc = session.StartedAtUtc,
            CompletedAtUtc = null,
            Guesses = Array.Empty<GuessDto>()
        };
    }

    public async Task<GameSessionDto> GetSessionAsync(
        string userId,
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        var session = await _sessionRepository.GetWithDetailsAsync(sessionId, cancellationToken)
            ?? throw new NotFoundException("Oyun oturumu bulunamadı.");

        if (!string.Equals(session.UserId, userId, StringComparison.Ordinal))
        {
            throw new ForbiddenException("Bu oyun oturumuna erişim yetkiniz yok.");
        }

        return MapToSessionDto(session);
    }

    public async Task<GuessResultDto> SubmitGuessAsync(
        string userId,
        Guid sessionId,
        GuessRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var session = await _sessionRepository.GetWithDetailsAsync(sessionId, cancellationToken)
            ?? throw new NotFoundException("Oyun oturumu bulunamadı.");

        if (!string.Equals(session.UserId, userId, StringComparison.Ordinal))
        {
            throw new ForbiddenException("Bu oyun oturumuna tahmin gönderme yetkiniz yok.");
        }

        if (session.Status != GameStatus.InProgress)
        {
            throw new BusinessValidationException("Bu oyun oturumu zaten tamamlanmış.");
        }

        var normalizedGuess = _wordEvaluator.NormalizeAndValidate(request.GuessText);
        var resultCode = _wordEvaluator.Evaluate(session.Word.Text, normalizedGuess);
        var attemptNumber = session.Guesses.Count + 1;

        var guess = new Guess
        {
            GameSessionId = session.Id,
            GuessText = normalizedGuess,
            ResultCode = resultCode,
            AttemptNumber = attemptNumber
        };

        var isWon = resultCode == new string('G', GameConstants.WordLength);
        var isLost = !isWon && attemptNumber >= session.MaxAttempts;

        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            await _guessRepository.AddAsync(guess, cancellationToken);

            if (isWon)
            {
                session.Status = GameStatus.Won;
                session.Score = (session.MaxAttempts - attemptNumber + 1) * 100;
                session.CompletedAtUtc = DateTime.UtcNow;
            }
            else if (isLost)
            {
                session.Status = GameStatus.Lost;
                session.Score = 0;
                session.CompletedAtUtc = DateTime.UtcNow;
            }

            if (isWon || isLost)
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user is not null)
                {
                    user.GamesPlayed += 1;
                    if (isWon)
                    {
                        user.GamesWon += 1;
                        user.TotalScore += session.Score;
                    }

                    var updateResult = await _userManager.UpdateAsync(user);
                    if (!updateResult.Succeeded)
                    {
                        throw new InvalidOperationException("Kullanıcı istatistikleri güncellenemedi.");
                    }
                }
            }

            await _unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }

        return new GuessResultDto
        {
            SessionId = session.Id,
            Status = session.Status,
            Score = session.Score,
            RemainingAttempts = Math.Max(0, session.MaxAttempts - attemptNumber),
            Guess = new GuessDto
            {
                AttemptNumber = guess.AttemptNumber,
                GuessText = guess.GuessText,
                ResultCode = guess.ResultCode,
                CreatedAtUtc = guess.CreatedAtUtc
            },
            TargetWord = session.Status == GameStatus.InProgress ? null : session.Word.Text
        };
    }

    private static GameSessionDto MapToSessionDto(GameSession session)
    {
        var guesses = session.Guesses
            .OrderBy(g => g.AttemptNumber)
            .Select(g => new GuessDto
            {
                AttemptNumber = g.AttemptNumber,
                GuessText = g.GuessText,
                ResultCode = g.ResultCode,
                CreatedAtUtc = g.CreatedAtUtc
            })
            .ToList();

        return new GameSessionDto
        {
            SessionId = session.Id,
            Status = session.Status,
            Difficulty = session.Word.Difficulty,
            Score = session.Score,
            MaxAttempts = session.MaxAttempts,
            RemainingAttempts = Math.Max(0, session.MaxAttempts - guesses.Count),
            TargetWord = session.Status == GameStatus.InProgress ? null : session.Word.Text,
            StartedAtUtc = session.StartedAtUtc,
            CompletedAtUtc = session.CompletedAtUtc,
            Guesses = guesses
        };
    }
}
