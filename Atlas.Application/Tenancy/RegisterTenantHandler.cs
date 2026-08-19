using Atlas.Application.Abstractions;
using Atlas.Application.Common;
using Atlas.Domain.Authorization;
using Atlas.Domain.Identity;
using Atlas.Domain.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Application.Tenancy;

public sealed record RegisterTenantCommand(
    string TenantName,
    string TenantSlug,
    string AdminEmail,
    string AdminFullName,
    string AdminPassword);

public sealed record RegisterTenantResult(
    Guid TenantId,
    string TenantSlug,
    Guid AdminUserId,
    string AdminEmail);

public sealed class RegisterTenantHandler
{
    private readonly IAppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IAuditService _audit;

    public RegisterTenantHandler(
        IAppDbContext db,
        IPasswordHasher passwordHasher,
        IAuditService audit)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _audit = audit;
    }

    public async Task<RegisterTenantResult> Handle(RegisterTenantCommand command, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.AdminPassword) || command.AdminPassword.Length < 8)
            throw new ValidationException("La contrasena debe tener al menos 8 caracteres.");

        var slug = command.TenantSlug.Trim().ToLowerInvariant();
        var email = command.AdminEmail.Trim().ToLowerInvariant();

        var slugExists = await _db.Tenants.AnyAsync(x => x.Slug == slug, ct);
        if (slugExists)
            throw new ConflictException($"Ya existe un tenant con slug '{slug}'.");

        var tenant = new Tenant(command.TenantName, slug);
        _db.Tenants.Add(tenant);

        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
        if (user is null)
        {
            user = new User(email, command.AdminFullName, _passwordHasher.Hash(command.AdminPassword));
            _db.Users.Add(user);
        }
        else if (!user.IsActive)
        {
            throw new ConflictException("El usuario administrador existe pero esta deshabilitado.");
        }

        var membershipExists = await _db.TenantUsers
            .IgnoreQueryFilters()
            .AnyAsync(x => x.TenantId == tenant.Id && x.UserId == user.Id, ct);

        // tenant.Id already assigned in constructor
        if (!membershipExists)
        {
            _db.TenantUsers.Add(new TenantUser(tenant.Id, user.Id));
        }

        var adminRole = new Role(tenant.Id, "Administrador", "Rol con todos los permisos base", isSystemRole: true);
        foreach (var code in PermissionCodes.All)
            adminRole.Grant(code);

        _db.Roles.Add(adminRole);
        _db.UserRoles.Add(new UserRole(tenant.Id, user.Id, adminRole.Id));

        await _db.SaveChangesAsync(ct);

        await _audit.WriteAsync(
            "tenant.registered",
            nameof(Tenant),
            tenant.Id,
            $"slug={tenant.Slug};admin={user.Email}",
            ct);

        return new RegisterTenantResult(tenant.Id, tenant.Slug, user.Id, user.Email);
    }
}
