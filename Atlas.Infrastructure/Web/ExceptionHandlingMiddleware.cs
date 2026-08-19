using System.Text.Json;
using Atlas.Application.Common;
using Atlas.Domain.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Atlas.Infrastructure.Web;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await WriteErrorAsync(context, ex);
        }
    }

    private async Task WriteErrorAsync(HttpContext context, Exception exception)
    {
        var (status, code, message, errors) = Map(exception);

        if (status >= 500)
            _logger.LogError(exception, "Unhandled error on {Path}", context.Request.Path);
        else
            _logger.LogWarning(exception, "Handled error on {Path}: {Message}", context.Request.Path, message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = status;

        var payload = new Dictionary<string, object?>
        {
            ["error"] = code,
            ["message"] = message
        };

        if (errors is not null)
            payload["errors"] = errors;

        if (_environment.IsDevelopment() && status >= 500)
            payload["detail"] = exception.ToString();

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }

    private static (int Status, string Code, string Message, object? Errors) Map(Exception exception) =>
        exception switch
        {
            ValidationException ex => (StatusCodes.Status400BadRequest, "validation_error", ex.Message, ex.Errors),
            DomainException ex => (StatusCodes.Status400BadRequest, "domain_error", ex.Message, null),
            NotFoundException ex => (StatusCodes.Status404NotFound, "not_found", ex.Message, null),
            ConflictException ex => (StatusCodes.Status409Conflict, "conflict", ex.Message, null),
            ForbiddenException ex => (StatusCodes.Status403Forbidden, "forbidden", ex.Message, null),
            UnauthorizedAppException ex => (StatusCodes.Status401Unauthorized, "unauthorized", ex.Message, null),
            UnauthorizedAccessException ex => (StatusCodes.Status401Unauthorized, "unauthorized", ex.Message, null),
            _ => (StatusCodes.Status500InternalServerError, "server_error", "Ocurrio un error inesperado.", null)
        };
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseAtlasExceptionHandling(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionHandlingMiddleware>();
}
