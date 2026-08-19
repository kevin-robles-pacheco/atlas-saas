using Atlas.Domain.Common;

namespace Atlas.Domain.Customers;

public sealed class Customer : TenantEntity
{
    private Customer()
    {
    }

    public Customer(Guid tenantId, string name, string? email = null)
    {
        if (tenantId == Guid.Empty)
            throw new DomainException("El tenant es obligatorio.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del cliente es obligatorio.");

        TenantId = tenantId;
        Name = name.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public string Name { get; private set; } = default!;
    public string? Email { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del cliente es obligatorio.");

        Name = name.Trim();
    }

    public void ChangeEmail(string? email)
    {
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
    }
}
