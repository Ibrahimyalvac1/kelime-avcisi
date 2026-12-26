using KelimeAvcisi.Business.DTOs.Game;
using KelimeAvcisi.Business.Exceptions;
using KelimeAvcisi.Business.Services.Implementations;
using KelimeAvcisi.DataAccess.Repositories;
using KelimeAvcisi.Entity.Entities;
using KelimeAvcisi.Entity.Enums;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace KelimeAvcisi.Tests;

public class GameServiceTests
{
    private readonly Mock<IGenericRepository<Word>> _wordRepoMock = new();
    private readonly Mock<IGameSessionRepository> _sessionRepoMock = new();
    private readonly Mock<IGenericRepository<Guess>> _guessRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<UserManager<AppUser>> _userManagerMock;
    private readonly WordEvaluator _wordEvaluator = new();

    public GameServiceTests()
    {
        var store = new Mock<IUserStore<AppUser>>();
        _userManagerMock = new Mock<UserManager<AppUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    private GameService CreateService() => new(
        _wordRepoMock.Object,
        _sessionRepoMock.Object,
        _guessRepoMock.Object,
        _unitOfWorkMock.Object,
        _userManagerMock.Object,
        _wordEvaluator);

    [Fact]
    public async Task StartGameAsync_HidesTargetWordInResponse()
    {
        _wordRepoMock
            .Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Word, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Word>
            {
                new() { Id = 1, Text = "KALEM", Difficulty = DifficultyLevel.Easy, IsActive = true }
            });

        var service = CreateService();
        var result = await service.StartGameAsync("user-1", new StartGameRequestDto());

        Assert.Equal(GameStatus.InProgress, result.Status);
        Assert.Null(result.TargetWord);
        Assert.Equal(6, result.RemainingAttempts);
    }

    [Fact]
    public async Task SubmitGuessAsync_DifferentUser_ThrowsForbiddenException()
    {
        var session = new GameSession
        {
            Id = Guid.NewGuid(),
            UserId = "owner-user",
            Word = new Word { Id = 1, Text = "KALEM" },
            Status = GameStatus.InProgress
        };

        _sessionRepoMock
            .Setup(r => r.GetWithDetailsAsync(session.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        var service = CreateService();

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            service.SubmitGuessAsync("other-user", session.Id, new GuessRequestDto { GuessText = "KİTAP" }));
    }

    [Fact]
    public async Task SubmitGuessAsync_CompletedSession_ThrowsBusinessValidationException()
    {
        var session = new GameSession
        {
            Id = Guid.NewGuid(),
            UserId = "user-1",
            Word = new Word { Id = 1, Text = "KALEM" },
            Status = GameStatus.Won
        };

        _sessionRepoMock
            .Setup(r => r.GetWithDetailsAsync(session.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        var service = CreateService();

        await Assert.ThrowsAsync<BusinessValidationException>(() =>
            service.SubmitGuessAsync("user-1", session.Id, new GuessRequestDto { GuessText = "KİTAP" }));
    }

    [Fact]
    public async Task SubmitGuessAsync_WinningGuess_SetsWonStatusAndCommitsTransaction()
    {
        var user = new AppUser { Id = "user-1", UserName = "oyuncu" };
        var session = new GameSession
        {
            Id = Guid.NewGuid(),
            UserId = "user-1",
            Word = new Word { Id = 1, Text = "KALEM" },
            Status = GameStatus.InProgress,
            MaxAttempts = 6,
            Guesses = new List<Guess>()
        };

        _sessionRepoMock
            .Setup(r => r.GetWithDetailsAsync(session.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        _userManagerMock
            .Setup(u => u.FindByIdAsync("user-1"))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(u => u.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Success);

        var service = CreateService();
        var result = await service.SubmitGuessAsync("user-1", session.Id, new GuessRequestDto { GuessText = "kalem" });

        Assert.Equal(GameStatus.Won, result.Status);
        Assert.Equal("GGGGG", result.Guess.ResultCode);
        Assert.Equal(600, result.Score);
        Assert.Equal("KALEM", result.TargetWord);
        Assert.Equal(1, user.GamesPlayed);
        Assert.Equal(1, user.GamesWon);
        Assert.Equal(600, user.TotalScore);
        _unitOfWorkMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SubmitGuessAsync_SixthWrongGuess_SetsLostStatusAndRevealsTargetWord()
    {
        var user = new AppUser { Id = "user-1", UserName = "oyuncu" };
        var existingGuesses = Enumerable.Range(1, 5)
            .Select(i => new Guess { AttemptNumber = i, GuessText = "BURUN", ResultCode = "BBBBB" })
            .ToList();

        var session = new GameSession
        {
            Id = Guid.NewGuid(),
            UserId = "user-1",
            Word = new Word { Id = 1, Text = "KALEM" },
            Status = GameStatus.InProgress,
            MaxAttempts = 6,
            Guesses = existingGuesses
        };

        _sessionRepoMock
            .Setup(r => r.GetWithDetailsAsync(session.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        _userManagerMock
            .Setup(u => u.FindByIdAsync("user-1"))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(u => u.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Success);

        var service = CreateService();
        var result = await service.SubmitGuessAsync("user-1", session.Id, new GuessRequestDto { GuessText = "BURUN" });

        Assert.Equal(GameStatus.Lost, result.Status);
        Assert.Equal(0, result.Score);
        Assert.Equal(0, result.RemainingAttempts);
        Assert.Equal("KALEM", result.TargetWord);
        Assert.Equal(1, user.GamesPlayed);
        Assert.Equal(0, user.GamesWon);
        Assert.Equal(0, user.TotalScore);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SubmitGuessAsync_UserUpdateFails_RollsBackTransaction()
    {
        var user = new AppUser { Id = "user-1", UserName = "oyuncu" };
        var session = new GameSession
        {
            Id = Guid.NewGuid(),
            UserId = "user-1",
            Word = new Word { Id = 1, Text = "KALEM" },
            Status = GameStatus.InProgress,
            MaxAttempts = 6,
            Guesses = new List<Guess>()
        };

        _sessionRepoMock
            .Setup(r => r.GetWithDetailsAsync(session.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        _userManagerMock
            .Setup(u => u.FindByIdAsync("user-1"))
            .ReturnsAsync(user);

        _userManagerMock
            .Setup(u => u.UpdateAsync(user))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "DB Error" }));

        var service = CreateService();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.SubmitGuessAsync("user-1", session.Id, new GuessRequestDto { GuessText = "KALEM" }));

        _unitOfWorkMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
