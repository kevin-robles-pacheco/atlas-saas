using Atlas.Application.Abstractions;

namespace Atlas.Infrastructure.Multitenancy;

public sealed class TenantContext : ITenantContext
{
    public Guid? TenantId { get; private set; }
    public string? TenantSlug { get; private set; }
    public bool HasTenant => TenantId.HasValue && TenantId != Guid.Empty;

    public void SetTenant(Guid tenantId, string? slug = null)
    {
        if (tenantId == Guid.Empty)
            throw new InvalidOperationException("TenantId vacio no es valido.");

        TenantId = tenantId;
        TenantSlug = slug;
    }

    public void Clear()
    {
        TenantId = null;
        TenantSlug = null;
    }
}
