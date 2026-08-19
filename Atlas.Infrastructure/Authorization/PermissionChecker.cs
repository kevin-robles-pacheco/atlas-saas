using Atlas.Application.Abstractions;
using Atlas.Application.Common;
using Atlas.Domain.Authorization;
using Atlas.Domain.Tenancy;
using Atlas.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Infrastructure.Authorization;

public sealed class PermissionChecker : IPermissionChecker
{
    private readonly AppDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUser _currentUser;

    public PermissionChecker(
        AppDbContext db,
        ITenantContext tenantContext,
        ICurrentUser currentUser)
    {
        _db = db;
        _tenantContext = tenantContext;
        _currentUser = currentUser;
    }

    public async Task<bool> HasPermissionAsync(string permissionCode, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            return false;

        if (!_tenantContext.HasTenant || _tenantContext.TenantId is null)
            return false;

        var code = permissionCode.Trim().ToLowerInvariant();
        var userId = _currentUser.UserId.Value;
        var tenantId = _tenantContext.TenantId.Value;

        var membership = await _db.TenantUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.UserId == userId && x.TenantId == tenantId && x.Status == TenantUserStatus.Active,
                cancellationToken);

        if (membership is null)
            return false;

        var roleIds = await _db.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.TenantId == tenantId)
            .Select(x => x.RoleId)
            .ToListAsync(cancellationToken);

        if (roleIds.Count == 0)
            return false;

        var roles = await _db.Roles
            .AsNoTracking()
            .Where(x => roleIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        return roles.Any(r => r.HasPermission(code));
    }

    public async Task EnsurePermissionAsync(string permissionCode, CancellationToken cancellationToken = default)
    {
        if (!await HasPermissionAsync(permissionCode, cancellationToken))
            throw new ForbiddenException($"No tienes el permiso '{permissionCode}'.");
    }
}
