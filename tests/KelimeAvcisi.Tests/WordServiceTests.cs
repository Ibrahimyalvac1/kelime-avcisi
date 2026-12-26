using System.Linq.Expressions;
using KelimeAvcisi.Business.DTOs.Words;
using KelimeAvcisi.Business.Exceptions;
using KelimeAvcisi.Business.Services.Implementations;
using KelimeAvcisi.DataAccess.Repositories;
using KelimeAvcisi.Entity.Entities;
using KelimeAvcisi.Entity.Enums;
using Moq;

namespace KelimeAvcisi.Tests;

public class WordServiceTests
{
    private readonly Mock<IGenericRepository<Word>> _wordRepoMock = new();
    private readonly Mock<IGenericRepository<GameSession>> _sessionRepoMock = new();
    private readonly WordEvaluator _wordEvaluator = new();

    private WordService CreateService() => new(_wordRepoMock.Object, _sessionRepoMock.Object, _wordEvaluator);

    [Fact]
    public async Task GetAllAsync_ReturnsWordsOrderedAlphabetically()
    {
        _wordRepoMock
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Word>
            {
                new() { Id = 1, Text = "ZAMAN", Difficulty = DifficultyLevel.Hard, IsActive = true },
                new() { Id = 2, Text = "BAHAR", Difficulty = DifficultyLevel.Medium, IsActive = true }
            });

        var service = CreateService();
        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("BAHAR", result[0].Text);
        Assert.Equal("ZAMAN", result[1].Text);
    }

    [Fact]
    public async Task CreateAsync_ValidTurkishWord_NormalizesAndSaves()
    {
        _wordRepoMock
            .Setup(r => r.AnyAsync(It.IsAny<Expression<Func<Word, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var service = CreateService();
        var result = await service.CreateAsync(new CreateWordRequestDto
        {
            Text = "çilek",
            Difficulty = DifficultyLevel.Easy
        });

        Assert.Equal("ÇİLEK", result.Text);
        Assert.Equal(DifficultyLevel.Easy, result.Difficulty);
        _wordRepoMock.Verify(r => r.AddAsync(It.Is<Word>(w => w.Text == "ÇİLEK"), It.IsAny<CancellationToken>()), Times.Once);
        _wordRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DuplicateWord_ThrowsConflictException()
    {
        _wordRepoMock
            .Setup(r => r.AnyAsync(It.IsAny<Expression<Func<Word, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var service = CreateService();

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(new CreateWordRequestDto { Text = "kalem", Difficulty = DifficultyLevel.Easy }));
    }

    [Fact]
    public async Task DeleteAsync_UnusedWord_RemovesAndSaves()
    {
        var word = new Word { Id = 10, Text = "ÇİLEK" };
        _wordRepoMock.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(word);
        _sessionRepoMock.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<GameSession, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var service = CreateService();
        await service.DeleteAsync(10);

        _wordRepoMock.Verify(r => r.Remove(word), Times.Once);
        _wordRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WordUsedInSession_ThrowsConflictException()
    {
        var word = new Word { Id = 1, Text = "KALEM" };
        _wordRepoMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(word);
        _sessionRepoMock.Setup(r => r.AnyAsync(It.IsAny<Expression<Func<GameSession, bool>>>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var service = CreateService();

        await Assert.ThrowsAsync<ConflictException>(() => service.DeleteAsync(1));
    }
}
