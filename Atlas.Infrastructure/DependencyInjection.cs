using Atlas.Application.Abstractions;
using Atlas.Infrastructure.Audit;
using Atlas.Infrastructure.Authorization;
using Atlas.Infrastructure.Identity;
using Atlas.Infrastructure.Multitenancy;
using Atlas.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Atlas.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<TenantContext>();
        services.AddScoped<ITenantContext>(sp => sp.GetRequiredService<TenantContext>());
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<IPasswordHasher, PasswordHasherService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPermissionChecker, PermissionChecker>();
        services.AddScoped<IAuditService, AuditService>();

        var connectionString = configuration.GetConnectionString("Atlas")
            ?? throw new InvalidOperationException(
                "Falta ConnectionStrings:Atlas. Revisa appsettings.json o variables de entorno.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
