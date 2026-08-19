using Atlas.Application.Abstractions;
using Atlas.Infrastructure.Authorization;
using Microsoft.AspNetCore.Http;

namespace Atlas.Api.Auth;

public sealed class RequirePermissionFilter : IEndpointFilter
{
    private readonly string _permission;

    public RequirePermissionFilter(string permission)
    {
        _permission = permission;
    }

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        var checker = context.HttpContext.RequestServices.GetRequiredService<IPermissionChecker>();
        if (!await checker.HasPermissionAsync(_permission, context.HttpContext.RequestAborted))
        {
            return Results.Json(new
            {
                error = "forbidden",
                message = $"No tienes el permiso '{_permission}'."
            }, statusCode: StatusCodes.Status403Forbidden);
        }

        return await next(context);
    }
}

public static class PermissionEndpointExtensions
{
    public static RouteHandlerBuilder RequirePermission(this RouteHandlerBuilder builder, string permission)
        => builder
            .RequireAuthorization()
            .AddEndpointFilter(new RequirePermissionFilter(permission));
}
