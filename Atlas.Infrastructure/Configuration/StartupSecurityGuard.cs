using Atlas.Infrastructure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Atlas.Infrastructure.Configuration;

public static class StartupSecurityGuard
{
    public const string DevPlaceholderJwtKey = "dev-only-change-me-super-secret-key-32chars!";

    public static void ValidateSecretsOrThrow(IConfiguration configuration, IHostEnvironment environment)
    {
        var jwtKey = configuration["Jwt:Key"];
        var connectionString = configuration.GetConnectionString("Atlas");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Falta ConnectionStrings:Atlas.");

        if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
            throw new InvalidOperationException("Jwt:Key debe existir y tener al menos 32 caracteres.");

        if (environment.IsProduction())
        {
            if (string.Equals(jwtKey, DevPlaceholderJwtKey, StringComparison.Ordinal))
                throw new InvalidOperationException(
                    "Jwt:Key de desarrollo detectada en Production. Usa un secreto real (env/vault).");

            if (connectionString.Contains("Password=atlas", StringComparison.OrdinalIgnoreCase) &&
                connectionString.Contains("Username=atlas", StringComparison.OrdinalIgnoreCase) &&
                connectionString.Contains("localhost", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Connection string de desarrollo local detectada en Production.");
            }
        }
    }
}
