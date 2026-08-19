using Atlas.Domain.Common;

namespace Atlas.Domain.Tenancy;

/// <summary>
/// Una empresa / espacio de trabajo dentro de Atlas SaaS.
/// </summary>
public sealed class Tenant : Entity
{
    private Tenant()
    {
        // EF Core
    }

    public Tenant(string name, string slug)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del tenant es obligatorio.");

        if (string.IsNullOrWhiteSpace(slug))
            throw new DomainException("El slug del tenant es obligatorio.");

        Name = name.Trim();
        Slug = slug.Trim().ToLowerInvariant();
        Status = TenantStatus.Active;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public string Name { get; private set; } = default!;
    public string Slug { get; private set; } = default!;
    public TenantStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public void Suspend()
    {
        if (Status == TenantStatus.Suspended)
            return;

        Status = TenantStatus.Suspended;
    }

    public void Activate()
    {
        Status = TenantStatus.Active;
    }
}
