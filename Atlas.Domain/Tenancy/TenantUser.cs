using Atlas.Domain.Common;

namespace Atlas.Domain.Tenancy;

/// <summary>
/// La llave de una persona a un departamento (empresa).
/// </summary>
public sealed class TenantUser : TenantEntity
{
    private TenantUser()
    {
    }

    public TenantUser(Guid tenantId, Guid userId)
    {
        if (tenantId == Guid.Empty)
            throw new DomainException("El tenant es obligatorio.");

        if (userId == Guid.Empty)
            throw new DomainException("El usuario es obligatorio.");

        TenantId = tenantId;
        UserId = userId;
        Status = TenantUserStatus.Active;
        JoinedAt = DateTimeOffset.UtcNow;
    }

    public Guid UserId { get; private set; }
    public TenantUserStatus Status { get; private set; }
    public DateTimeOffset JoinedAt { get; private set; }

    public bool CanOperate => Status == TenantUserStatus.Active;

    public void Activate() => Status = TenantUserStatus.Active;

    public void Disable() => Status = TenantUserStatus.Disabled;
}
