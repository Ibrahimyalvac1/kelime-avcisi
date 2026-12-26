using System.Globalization;
using KelimeAvcisi.DataAccess.Context;
using KelimeAvcisi.Entity.Constants;
using KelimeAvcisi.Entity.Entities;
using KelimeAvcisi.Entity.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KelimeAvcisi.DataAccess.Seed;

/// <summary>
/// Roller, başlangıç kullanıcıları ve 5 harfli Türkçe kelime havuzu için idempotent seed sınıfı.
/// </summary>
public static class DbSeeder
{
    private static readonly (string Text, DifficultyLevel Difficulty)[] InitialWords =
    [
        ("KALEM", DifficultyLevel.Easy),
        ("KİTAP", DifficultyLevel.Easy),
        ("MASAL", DifficultyLevel.Easy),
        ("GÜNEŞ", DifficultyLevel.Easy),
        ("DENİZ", DifficultyLevel.Easy),
        ("BULUT", DifficultyLevel.Medium),
        ("ÇİÇEK", DifficultyLevel.Medium),
        ("ORMAN", DifficultyLevel.Medium),
        ("ŞEHİR", DifficultyLevel.Medium),
        ("BAHAR", DifficultyLevel.Medium),
        ("SOĞUK", DifficultyLevel.Hard),
        ("SICAK", DifficultyLevel.Hard),
        ("SEVGİ", DifficultyLevel.Easy),
        ("İNSAN", DifficultyLevel.Medium),
        ("ZAMAN", DifficultyLevel.Hard)
    ];

    public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var provider = scope.ServiceProvider;

        var context = provider.GetRequiredService<AppDbContext>();
        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = provider.GetRequiredService<UserManager<AppUser>>();
        var seedOptions = provider.GetRequiredService<IOptions<SeedOptions>>().Value;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        if (context.Database.IsSqlite())
        {
            await context.Database.MigrateAsync(cancellationToken);
        }
        else
        {
            await context.Database.EnsureCreatedAsync(cancellationToken);
        }

        await EnsureRoleAsync(roleManager, "Admin");
        await EnsureRoleAsync(roleManager, "User");

        await EnsureUserAsync(
            userManager,
            seedOptions.AdminEmail,
            "admin",
            "Sistem Yöneticisi",
            seedOptions.AdminPassword,
            "Admin",
            logger);

        await EnsureUserAsync(
            userManager,
            seedOptions.UserEmail,
            "oyuncu",
            "Kelime Avcısı",
            seedOptions.UserPassword,
            "User",
            logger);

        await SeedWordsAsync(context, cancellationToken);
    }

    private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<AppUser> userManager,
        string email,
        string userName,
        string displayName,
        string password,
        string role,
        ILogger logger)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed kullanıcısı ({Role}) için e-posta veya parola yapılandırılmadığı için atlandı.", role);
            return;
        }

        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser is not null)
        {
            if (!await userManager.IsInRoleAsync(existingUser, role))
            {
                await userManager.AddToRoleAsync(existingUser, role);
            }
            return;
        }

        var user = new AppUser
        {
            Email = email,
            UserName = userName,
            DisplayName = displayName,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
        else
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            logger.LogWarning("Seed kullanıcısı ({Email}) oluşturulamadı: {Errors}", email, errors);
        }
    }

    private static async Task SeedWordsAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        var trCulture = CultureInfo.GetCultureInfo(GameConstants.CultureName);
        var existingTexts = await context.Words
            .AsNoTracking()
            .Select(w => w.Text)
            .ToListAsync(cancellationToken);

        var existingSet = new HashSet<string>(existingTexts, StringComparer.Create(trCulture, ignoreCase: true));
        var newWords = new List<Word>();

        foreach (var (rawText, difficulty) in InitialWords)
        {
            var normalized = rawText.Trim().ToUpper(trCulture);
            if (normalized.Length != GameConstants.WordLength || existingSet.Contains(normalized))
            {
                continue;
            }

            existingSet.Add(normalized);
            newWords.Add(new Word
            {
                Text = normalized,
                Difficulty = difficulty,
                IsActive = true
            });
        }

        if (newWords.Count > 0)
        {
            await context.Words.AddRangeAsync(newWords, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
