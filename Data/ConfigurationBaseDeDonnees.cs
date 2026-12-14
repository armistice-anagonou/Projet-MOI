using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Moi.Data;

public static class ConfigurationBaseDeDonnees
{
    public static IServiceCollection AjouterBaseDeDonnees(
        this IServiceCollection services, IConfiguration config)
    {
        var chaineConnexion = ConstruireChaineConnexion(config);

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(chaineConnexion, npgsql =>
                // Le plan gratuit peut mettre la base en veille : on réessaie à son réveil.
                npgsql.EnableRetryOnFailure(
                    maxRetryCount: 3,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorCodesToAdd: null)));

        return services;
    }

    // Crée ou met à jour les tables au démarrage.
    public static WebApplication AppliquerMigrations(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
        return app;
    }

    // Accepte une URL (postgresql://user:pass@host/db?...) ou une chaîne Npgsql classique.
    private static string ConstruireChaineConnexion(IConfiguration config)
    {
        var brute = config.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(brute))
            throw new InvalidOperationException(
                "ConnectionStrings:Default est manquante (variable ConnectionStrings__Default sur Render, user-secrets en local).");

        if (!brute.StartsWith("postgres", StringComparison.OrdinalIgnoreCase))
            return brute;

        var uri = new Uri(brute);
        var identifiants = uri.UserInfo.Split(':', 2);

        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(identifiants[0]),
            Password = identifiants.Length > 1 ? Uri.UnescapeDataString(identifiants[1]) : null,
            SslMode = SslMode.Require,
            Timeout = 30,
            MaxPoolSize = 5
        }.ConnectionString;
    }
}