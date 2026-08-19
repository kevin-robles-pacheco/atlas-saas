namespace Atlas.Domain.Common;

/// <summary>
/// Marca entidades que pertenecen a un tenant (una empresa).
/// </summary>
public interface ITenantEntity
{
    Guid TenantId { get; }
}
