using KelimeAvcisi.DataAccess.Context;
using KelimeAvcisi.DataAccess.Repositories;
using KelimeAvcisi.DataAccess.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace KelimeAvcisi.DataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccessServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var databaseUrl = configuration["DATABASE_URL"]
            ?? Environment.GetEnvironmentVariable("DATABASE_URL");

        var provider = configuration["DatabaseProvider"];
        var usePostgres = string.Equals(provider, "PostgreSQL", StringComparison.OrdinalIgnoreCase)
            || string.Equals(provider, "Postgres", StringComparison.OrdinalIgnoreCase)
            || !string.IsNullOrWhiteSpace(databaseUrl);

        services.AddDbContext<AppDbContext>(options =>
        {
            if (usePostgres)
            {
                var rawConnection = !string.IsNullOrWhiteSpace(databaseUrl)
                    ? databaseUrl
                    : configuration.GetConnectionString("DefaultConnection")
                      ?? throw new InvalidOperationException("PostgreSQL bağlantı dizesi (DATABASE_URL veya DefaultConnection) bulunamadı.");

                var npgsqlConnection = NormalizePostgresConnectionString(rawConnection);
                options.UseNpgsql(npgsqlConnection);
            }
            else
            {
                var sqliteConnection = configuration.GetConnectionString("DefaultConnection")
                    ?? "Data Source=kelimeavcisi.db";
                options.UseSqlite(sqliteConnection);
            }
        });

        services.Configure<SeedOptions>(configuration.GetSection(SeedOptions.SectionName));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IGameSessionRepository, GameSessionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    private static string NormalizePostgresConnectionString(string rawConnection)
    {
        if (!rawConnection.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !rawConnection.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return rawConnection;
        }

        var uri = new Uri(rawConnection);
        var userInfo = uri.UserInfo.Split(':', 2);

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty,
            SslMode = SslMode.Require
        };

        return builder.ConnectionString;
    }
}
