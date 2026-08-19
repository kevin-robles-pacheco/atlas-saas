using Atlas.Domain.Catalog;
using Atlas.Domain.Common;
using Atlas.Domain.Customers;
using Atlas.Domain.Sales;

namespace Atlas.Tests.Domain;

public class SaleTests
{
    private static readonly Guid LunaId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid MariscosId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public void Venta_calcula_total_con_items()
    {
        var customer = new Customer(LunaId, "Ana");
        var bread = new Product(LunaId, "Pan de caja", "PAN-01", 10m);
        var cake = new Product(LunaId, "Pastel", "PAS-01", 50m);
        var sale = new Sale(LunaId, customer);

        sale.AddItem(bread, 2);
        sale.AddItem(cake, 1);

        Assert.Equal(70m, sale.Total);
        Assert.Equal(2, sale.Items.Count);
        Assert.Equal(SaleStatus.Confirmed, sale.Status);
    }

    [Fact]
    public void Venta_rechaza_producto_de_otro_tenant()
    {
        var customer = new Customer(LunaId, "Ana");
        var shrimp = new Product(MariscosId, "Camaron", "CAM-01", 100m);
        var sale = new Sale(LunaId, customer);

        var ex = Assert.Throws<DomainException>(() => sale.AddItem(shrimp, 1));

        Assert.Contains("otra empresa", ex.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0m, sale.Total);
    }

    [Fact]
    public void Venta_rechaza_cliente_de_otro_tenant()
    {
        var customer = new Customer(MariscosId, "Restaurante Costa");

        var ex = Assert.Throws<DomainException>(() => new Sale(LunaId, customer));

        Assert.Contains("no pertenece", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Venta_cancelada_no_acepta_items()
    {
        var customer = new Customer(LunaId, "Ana");
        var bread = new Product(LunaId, "Pan de caja", "PAN-01", 10m);
        var sale = new Sale(LunaId, customer);

        sale.Cancel();

        Assert.Throws<DomainException>(() => sale.AddItem(bread, 1));
    }
}
