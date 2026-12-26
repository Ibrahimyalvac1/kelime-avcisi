using KelimeAvcisi.Business.DTOs.Auth;
using KelimeAvcisi.Business.Exceptions;
using KelimeAvcisi.Business.Options;
using KelimeAvcisi.Business.Services.Implementations;
using KelimeAvcisi.Entity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;

namespace KelimeAvcisi.Tests;

public class AuthServiceTests
{
    private readonly Mock<UserManager<AppUser>> _userManagerMock;
    private readonly IOptions<JwtOptions> _jwtOptions;

    public AuthServiceTests()
    {
        var store = new Mock<IUserStore<AppUser>>();
        _userManagerMock = new Mock<UserManager<AppUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

        _jwtOptions = Microsoft.Extensions.Options.Options.Create(new JwtOptions
        {
            Issuer = "KelimeAvcisi.API",
            Audience = "KelimeAvcisi.Client",
            SecretKey = "Test_Secret_Key_At_Least_32_Characters_Long!",
            ExpirationMinutes = 60
        });
    }

    private AuthService CreateService() => new(_userManagerMock.Object, _jwtOptions);

    [Fact]
    public async Task RegisterAsync_ValidRequest_CreatesUserAndReturnsJwt()
    {
        var request = new RegisterRequestDto
        {
            UserName = "yeni_oyuncu",
            Email = "yeni@kelimeavcisi.local",
            DisplayName = "Yeni Oyuncu",
            Password = "Password123!"
        };

        _userManagerMock.Setup(u => u.FindByEmailAsync(request.Email)).ReturnsAsync((AppUser?)null);
        _userManagerMock.Setup(u => u.FindByNameAsync(request.UserName)).ReturnsAsync((AppUser?)null);
        _userManagerMock.Setup(u => u.CreateAsync(It.IsAny<AppUser>(), request.Password)).ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(u => u.AddToRoleAsync(It.IsAny<AppUser>(), "User")).ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(u => u.GetRolesAsync(It.IsAny<AppUser>())).ReturnsAsync(new List<string> { "User" });

        var service = CreateService();
        var result = await service.RegisterAsync(request);

        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal("yeni_oyuncu", result.UserName);
        Assert.Contains("User", result.Roles);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsConflictException()
    {
        _userManagerMock
            .Setup(u => u.FindByEmailAsync("varolan@kelimeavcisi.local"))
            .ReturnsAsync(new AppUser { Email = "varolan@kelimeavcisi.local" });

        var service = CreateService();

        await Assert.ThrowsAsync<ConflictException>(() => service.RegisterAsync(new RegisterRequestDto
        {
            UserName = "oyuncu",
            Email = "varolan@kelimeavcisi.local",
            Password = "Password123!"
        }));
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsUnauthorizedAccessException()
    {
        var user = new AppUser { Id = "u1", UserName = "oyuncu", Email = "oyuncu@kelimeavcisi.local" };
        _userManagerMock.Setup(u => u.FindByEmailAsync("oyuncu")).ReturnsAsync((AppUser?)null);
        _userManagerMock.Setup(u => u.FindByNameAsync("oyuncu")).ReturnsAsync(user);
        _userManagerMock.Setup(u => u.CheckPasswordAsync(user, "yanlis")).ReturnsAsync(false);

        var service = CreateService();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.LoginAsync(new LoginRequestDto
        {
            EmailOrUserName = "oyuncu",
            Password = "yanlis"
        }));
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsJwtResponse()
    {
        var user = new AppUser { Id = "u1", UserName = "oyuncu", DisplayName = "Oyuncu", Email = "oyuncu@kelimeavcisi.local" };
        _userManagerMock.Setup(u => u.FindByEmailAsync("oyuncu@kelimeavcisi.local")).ReturnsAsync(user);
        _userManagerMock.Setup(u => u.CheckPasswordAsync(user, "Password123!")).ReturnsAsync(true);
        _userManagerMock.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "User" });

        var service = CreateService();
        var result = await service.LoginAsync(new LoginRequestDto
        {
            EmailOrUserName = "oyuncu@kelimeavcisi.local",
            Password = "Password123!"
        });

        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Equal("u1", result.UserId);
        Assert.Contains("User", result.Roles);
    }
}
