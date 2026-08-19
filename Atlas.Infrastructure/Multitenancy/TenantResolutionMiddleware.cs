using Atlas.Application.Abstractions;
using Atlas.Domain.Tenancy;
using Atlas.Infrastructure.Multitenancy;
using Atlas.Infrastructure.Persistence;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Atlas.Infrastructure.Multitenancy;

public sealed class TenantResolutionMiddleware
{
    public const string TenantHeaderName = "X-Tenant-Id";

    private static readonly PathString[] SkipPrefixes =
    [
        new("/health"),
        new("/api/auth"),
        new("/api/platform")
    ];

    private readonly RequestDelegate _next;

    public TenantResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (ShouldSkip(context.Request.Path))
        {
            await _next(context);
            return;
        }

        // Solo resolvemos tenant si hay autenticacion o si el header viene (para claridad de error).
        if (context.User.Identity?.IsAuthenticated != true)
        {
            await _next(context);
            return;
        }

        var tenantContext = context.RequestServices.GetRequiredService<TenantContext>();
        var db = context.RequestServices.GetRequiredService<AppDbContext>();
        var currentUser = context.RequestServices.GetRequiredService<ICurrentUser>();

        if (!context.Request.Headers.TryGetValue(TenantHeaderName, out var raw) ||
            !Guid.TryParse(raw.ToString(), out var tenantId))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "missing_tenant",
                message = $"Debes enviar la cabecera {TenantHeaderName} con el Guid del tenant."
            });
            return;
        }

        var tenant = await db.Tenants.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == tenantId && x.Status == TenantStatus.Active);

        if (tenant is null)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "tenant_not_found",
                message = "El tenant no existe o no esta activo."
            });
            return;
        }

        if (currentUser.UserId is null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "unauthenticated",
                message = "Usuario no autenticado."
            });
            return;
        }

        var membership = await db.TenantUsers
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.TenantId == tenantId &&
                x.UserId == currentUser.UserId.Value &&
                x.Status == TenantUserStatus.Active);

        if (membership is null)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "tenant_forbidden",
                message = "No perteneces a este tenant o tu acceso esta deshabilitado."
            });
            return;
        }

        tenantContext.SetTenant(tenant.Id, tenant.Slug);
        await _next(context);
    }

    private static bool ShouldSkip(PathString path)
    {
        if (path == "/" )
            return true;

        foreach (var prefix in SkipPrefixes)
        {
            if (path.StartsWithSegments(prefix))
                return true;
        }

        return false;
    }
}

public static class TenantResolutionMiddlewareExtensions
{
    public static IApplicationBuilder UseTenantResolution(this IApplicationBuilder app)
        => app.UseMiddleware<TenantResolutionMiddleware>();
}
