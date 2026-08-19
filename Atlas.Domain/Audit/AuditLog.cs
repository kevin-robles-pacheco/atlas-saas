using Atlas.Domain.Common;

namespace Atlas.Domain.Audit;

/// <summary>
/// Rastro de una accion importante. No es un log de basura.
/// </summary>
public sealed class AuditLog : Entity
{
    private AuditLog()
    {
    }

    public AuditLog(
        string action,
        string entityName,
        Guid? entityId,
        Guid? tenantId,
        Guid? userId,
        string? details = null)
    {
        if (string.IsNullOrWhiteSpace(action))
            throw new DomainException("La accion de auditoria es obligatoria.");

        if (string.IsNullOrWhiteSpace(entityName))
            throw new DomainException("La entidad auditada es obligatoria.");

        Action = action.Trim();
        EntityName = entityName.Trim();
        EntityId = entityId;
        TenantId = tenantId;
        UserId = userId;
        Details = details?.Trim();
        OccurredAt = DateTimeOffset.UtcNow;
    }

    public string Action { get; private set; } = default!;
    public string EntityName { get; private set; } = default!;
    public Guid? EntityId { get; private set; }
    public Guid? TenantId { get; private set; }
    public Guid? UserId { get; private set; }
    public string? Details { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
}
