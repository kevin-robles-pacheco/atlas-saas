namespace Atlas.Application.Abstractions;

/// <summary>
/// Contexto de la empresa actual para el request (o proceso) en curso.
/// </summary>
public interface ITenantContext
{
    Guid? TenantId { get; }
    string? TenantSlug { get; }
    bool HasTenant { get; }
}
