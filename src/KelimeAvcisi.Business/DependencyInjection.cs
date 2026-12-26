using KelimeAvcisi.Business.Options;
using KelimeAvcisi.Business.Services.Implementations;
using KelimeAvcisi.Business.Services.Interfaces;
using KelimeAvcisi.DataAccess;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KelimeAvcisi.Business;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDataAccessServices(configuration);

        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .Validate(options => options.IsSecretKeyValid(out _), "Jwt:SecretKey eksik, 32 karakterden kısa veya güvensiz varsayılan değer içeriyor.")
            .ValidateOnStart();

        services.AddSingleton<IWordEvaluator, WordEvaluator>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IGameService, GameService>();
        services.AddScoped<IWordService, WordService>();

        return services;
    }
}
