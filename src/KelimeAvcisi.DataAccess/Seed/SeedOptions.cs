namespace KelimeAvcisi.DataAccess.Seed;

/// <summary>
/// Başlangıç seed kullanıcıları için yapılandırma seçenekleri.
/// </summary>
public class SeedOptions
{
    public const string SectionName = "Seed";

    public string AdminEmail { get; set; } = "admin@kelimeavcisi.local";
    public string AdminPassword { get; set; } = string.Empty;
    public string UserEmail { get; set; } = "oyuncu@kelimeavcisi.local";
    public string UserPassword { get; set; } = string.Empty;
}
