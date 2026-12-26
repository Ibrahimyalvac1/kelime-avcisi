namespace KelimeAvcisi.Business.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    private static readonly string[] InsecurePrefixes =
    [
        "REPLACE_WITH_",
        "CHANGE_ME",
        "YOUR_SECRET",
        "DEFAULT_"
    ];

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public int ExpirationMinutes { get; set; } = 60;

    public bool IsSecretKeyValid(out string error)
    {
        if (string.IsNullOrWhiteSpace(SecretKey))
        {
            error = "Jwt:SecretKey yapılandırması eksik veya boş.";
            return false;
        }

        if (SecretKey.Length < 32)
        {
            error = "Jwt:SecretKey en az 32 karakter uzunluğunda olmalıdır.";
            return false;
        }

        if (InsecurePrefixes.Any(prefix => SecretKey.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
        {
            error = "Jwt:SecretKey güvensiz varsayılan/yer tutucu değer içeriyor.";
            return false;
        }

        error = string.Empty;
        return true;
    }
}
