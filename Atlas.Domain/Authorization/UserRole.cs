using Atlas.Domain.Common;

namespace Atlas.Domain.Authorization;

/// <summary>
/// Asignacion de un rol a un usuario dentro de un tenant.
/// </summary>
public sealed class UserRole : TenantEntity
{
    private UserRole()
    {
    }

    public UserRole(Guid tenantId, Guid userId, Guid roleId)
    {
        if (tenantId == Guid.Empty)
            throw new DomainException("El tenant es obligatorio.");

        if (userId == Guid.Empty)
            throw new DomainException("El usuario es obligatorio.");

        if (roleId == Guid.Empty)
            throw new DomainException("El rol es obligatorio.");

        TenantId = tenantId;
        UserId = userId;
        RoleId = roleId;
        AssignedAt = DateTimeOffset.UtcNow;
    }

    public Guid UserId { get; private set; }
    public Guid RoleId { get; private set; }
    public DateTimeOffset AssignedAt { get; private set; }
}
