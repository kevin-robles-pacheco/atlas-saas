using Atlas.Domain.Common;

namespace Atlas.Domain.Catalog;

public sealed class Product : TenantEntity
{
    private Product()
    {
    }

    public Product(Guid tenantId, string name, string sku, decimal price)
    {
        if (tenantId == Guid.Empty)
            throw new DomainException("El tenant es obligatorio.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("El nombre del producto es obligatorio.");

        if (string.IsNullOrWhiteSpace(sku))
            throw new DomainException("El SKU es obligatorio.");

        if (price < 0)
            throw new DomainException("El precio no puede ser negativo.");

        TenantId = tenantId;
        Name = name.Trim();
        Sku = sku.Trim().ToUpperInvariant();
        Price = price;
        IsActive = true;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public string Name { get; private set; } = default!;
    public string Sku { get; private set; } = default!;
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public void ChangePrice(decimal price)
    {
        if (price < 0)
            throw new DomainException("El precio no puede ser negativo.");

        Price = price;
    }

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;
}
