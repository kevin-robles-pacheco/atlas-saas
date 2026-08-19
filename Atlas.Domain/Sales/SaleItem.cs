using Atlas.Domain.Common;

namespace Atlas.Domain.Sales;

public sealed class SaleItem : Entity
{
    private SaleItem()
    {
    }

    internal SaleItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        if (productId == Guid.Empty)
            throw new DomainException("El producto es obligatorio.");

        if (string.IsNullOrWhiteSpace(productName))
            throw new DomainException("El nombre del producto es obligatorio.");

        if (quantity <= 0)
            throw new DomainException("La cantidad debe ser mayor a cero.");

        if (unitPrice < 0)
            throw new DomainException("El precio no puede ser negativo.");

        ProductId = productId;
        ProductName = productName.Trim();
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = default!;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal LineTotal => Quantity * UnitPrice;
}
