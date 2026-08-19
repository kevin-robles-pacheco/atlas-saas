namespace Atlas.Domain.Common;

/// <summary>
/// Entidad que siempre pertenece a un tenant.
/// </summary>
public abstract class TenantEntity : Entity, ITenantEntity
{
    public Guid TenantId { get; protected set; }
}
