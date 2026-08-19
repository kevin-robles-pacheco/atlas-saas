using Atlas.Domain.Catalog;
using Atlas.Domain.Common;
using Atlas.Domain.Customers;

namespace Atlas.Domain.Sales;

/// <summary>
/// Venta de un tenant. Aqui vive el nucleo multi-tenant del dia a dia.
/// </summary>
public sealed class Sale : TenantEntity
{
    private readonly List<SaleItem> _items = [];

    private Sale()
    {
    }

    public Sale(Guid tenantId, Customer customer)
    {
        if (tenantId == Guid.Empty)
            throw new DomainException("El tenant es obligatorio.");

        if (customer is null)
            throw new DomainException("El cliente es obligatorio.");

        if (customer.TenantId != tenantId)
            throw new DomainException("El cliente no pertenece al tenant de la venta.");

        TenantId = tenantId;
        CustomerId = customer.Id;
        Status = SaleStatus.Confirmed;
        CreatedAt = DateTimeOffset.UtcNow;
        RecalculateTotal();
    }

    public Guid CustomerId { get; private set; }
    public SaleStatus Status { get; private set; }
    public decimal Total { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyCollection<SaleItem> Items => _items.AsReadOnly();

    public void AddItem(Product product, int quantity)
    {
        EnsureEditable();

        if (product is null)
            throw new DomainException("El producto es obligatorio.");

        if (product.TenantId != TenantId)
            throw new DomainException("No se puede vender un producto de otra empresa.");

        if (!product.IsActive)
            throw new DomainException("El producto no esta activo.");

        var item = new SaleItem(product.Id, product.Name, quantity, product.Price);
        _items.Add(item);
        RecalculateTotal();
    }

    public void Cancel()
    {
        if (Status == SaleStatus.Cancelled)
            return;

        Status = SaleStatus.Cancelled;
    }

    private void EnsureEditable()
    {
        if (Status == SaleStatus.Cancelled)
            throw new DomainException("No se puede modificar una venta cancelada.");
    }

    private void RecalculateTotal()
    {
        Total = _items.Sum(x => x.LineTotal);
    }
}
