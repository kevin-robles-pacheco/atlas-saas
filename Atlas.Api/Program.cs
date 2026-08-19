using System.Text;
using Atlas.Application;
using Atlas.Application.Abstractions;
using Atlas.Application.Catalog;
using Atlas.Application.Customers;
using Atlas.Application.Identity;
using Atlas.Application.Sales;
using Atlas.Application.Tenancy;
using Atlas.Domain.Authorization;
using Atlas.Infrastructure;
using Atlas.Infrastructure.Configuration;
using Atlas.Infrastructure.Identity;
using Atlas.Infrastructure.Multitenancy;
using Atlas.Infrastructure.Persistence;
using Atlas.Infrastructure.Web;
using Atlas.Api.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

StartupSecurityGuard.ValidateSecretsOrThrow(builder.Configuration, builder.Environment);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();

var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName);
builder.Services.Configure<JwtOptions>(jwtSection);
var jwt = jwtSection.Get<JwtOptions>() ?? new JwtOptions();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.UseAtlasExceptionHandling();
app.UseAuthentication();
app.UseTenantResolution();
app.UseAtlasRequestLogging();
app.UseAuthorization();

app.MapGet("/", () => Results.Ok(new
{
    product = "Atlas SaaS",
    message = "Parte IV: calidad, seguridad y operacion basica."
}));

app.MapGet("/health/live", () => Results.Ok(new
{
    status = "Live",
    utc = DateTimeOffset.UtcNow
}));

app.MapGet("/health/ready", async (AppDbContext db, CancellationToken ct) =>
{
    var canConnect = await db.Database.CanConnectAsync(ct);
    return canConnect
        ? Results.Ok(new { status = "Ready", database = "Connected", utc = DateTimeOffset.UtcNow })
        : Results.Json(new { status = "NotReady", database = "Unavailable", utc = DateTimeOffset.UtcNow }, statusCode: 503);
});

// Compatibilidad: /health == ready
app.MapGet("/health", async (AppDbContext db, CancellationToken ct) =>
{
    var canConnect = await db.Database.CanConnectAsync(ct);
    return canConnect
        ? Results.Ok(new { status = "Healthy", database = "Connected", utc = DateTimeOffset.UtcNow })
        : Results.Json(new { status = "Degraded", database = "Unavailable", utc = DateTimeOffset.UtcNow }, statusCode: 503);
});

app.MapPost("/api/platform/tenants", async (
    RegisterTenantCommand command,
    RegisterTenantHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.Handle(command, ct);
    return Results.Created($"/api/platform/tenants/{result.TenantId}", result);
});

app.MapPost("/api/auth/login", async (
    LoginCommand command,
    LoginHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.Handle(command, ct);
    return Results.Ok(result);
});

app.MapGet("/api/me", (ICurrentUser user, ITenantContext tenant) =>
{
    return Results.Ok(new
    {
        user.UserId,
        user.Email,
        tenant.TenantId,
        tenant.TenantSlug
    });
}).RequireAuthorization();

app.MapPost("/api/customers", async (
    CreateCustomerCommand command,
    CreateCustomerHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.Handle(command, ct);
    return Results.Created($"/api/customers/{result.Id}", result);
}).RequirePermission(PermissionCodes.CustomersCreate);

app.MapGet("/api/customers", async (
    ListCustomersHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.Handle(ct);
    return Results.Ok(result);
}).RequirePermission(PermissionCodes.CustomersRead);

app.MapPost("/api/products", async (
    CreateProductCommand command,
    CreateProductHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.Handle(command, ct);
    return Results.Created($"/api/products/{result.Id}", result);
}).RequirePermission(PermissionCodes.ProductsCreate);

app.MapGet("/api/products", async (
    ListProductsHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.Handle(ct);
    return Results.Ok(result);
}).RequirePermission(PermissionCodes.ProductsRead);

app.MapPost("/api/sales", async (
    CreateSaleCommand command,
    CreateSaleHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.Handle(command, ct);
    return Results.Created($"/api/sales/{result.Id}", result);
}).RequirePermission(PermissionCodes.SalesCreate);

app.MapGet("/api/sales", async (
    ListSalesHandler handler,
    CancellationToken ct) =>
{
    var result = await handler.Handle(ct);
    return Results.Ok(result);
}).RequirePermission(PermissionCodes.SalesRead);

app.Run();

public partial class Program;
