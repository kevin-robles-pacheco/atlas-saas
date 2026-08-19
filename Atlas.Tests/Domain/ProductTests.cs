using Atlas.Domain.Common;
using Atlas.Domain.Catalog;

namespace Atlas.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void Producto_no_acepta_precio_negativo()
    {
        var tenantId = Guid.NewGuid();

        Assert.Throws<DomainException>(() =>
            new Product(tenantId, "X", "SKU-1", -1m));
    }

    [Fact]
    public void Producto_normaliza_sku()
    {
        var product = new Product(Guid.NewGuid(), "Harina", " har-01 ", 5m);

        Assert.Equal("HAR-01", product.Sku);
    }
}
