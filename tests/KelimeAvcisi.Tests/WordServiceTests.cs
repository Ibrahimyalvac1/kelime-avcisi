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
    private readonly WordEvaluator _wordEvaluator = new();

    private WordService CreateService() => new(_wordRepoMock.Object, _wordEvaluator);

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
}
