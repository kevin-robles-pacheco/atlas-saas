using Atlas.Domain.Customers;
using Atlas.Domain.Tenancy;
using Atlas.Infrastructure.Multitenancy;
using Atlas.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Tests.Persistence;

public class TenantQueryFilterTests
{
    [Fact]
    public async Task Filtro_solo_devuelve_clientes_del_tenant_actual()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var tenantContext = new TenantContext();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options, tenantContext);
        await db.Database.EnsureCreatedAsync();

        var luna = new Tenant("Panaderia Luna", "luna");
        var mariscos = new Tenant("Mariscos del Pacifico", "mariscos");
        db.Tenants.AddRange(luna, mariscos);
        await db.SaveChangesAsync();

        db.Customers.AddRange(
            new Customer(luna.Id, "Ana"),
            new Customer(mariscos.Id, "Restaurante Costa"));
        await db.SaveChangesAsync();

        tenantContext.SetTenant(luna.Id);
        db.ChangeTracker.Clear();
        var lunaCustomers = await db.Customers.AsNoTracking().ToListAsync();
        Assert.Single(lunaCustomers);
        Assert.Equal("Ana", lunaCustomers[0].Name);

        tenantContext.SetTenant(mariscos.Id);
        db.ChangeTracker.Clear();
        var mariscosCustomers = await db.Customers.AsNoTracking().ToListAsync();
        Assert.Single(mariscosCustomers);
        Assert.Equal("Restaurante Costa", mariscosCustomers[0].Name);

        // Sin tenant: TenantFilterId = Guid.Empty -> no hay filas (no exponer todo "por error")
        tenantContext.Clear();
        db.ChangeTracker.Clear();
        Assert.Empty(await db.Customers.AsNoTracking().ToListAsync());

        // Solo cuando el codigo de plataforma lo pide de forma explicita
        var all = await db.Customers.IgnoreQueryFilters().AsNoTracking().ToListAsync();
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task Venta_persiste_items_owned()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var tenantContext = new TenantContext();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options, tenantContext);
        await db.Database.EnsureCreatedAsync();

        var luna = new Tenant("Panaderia Luna", "luna");
        db.Tenants.Add(luna);
        await db.SaveChangesAsync();
        tenantContext.SetTenant(luna.Id);

        var customer = new Customer(luna.Id, "Ana");
        var product = new Atlas.Domain.Catalog.Product(luna.Id, "Pan", "PAN-01", 10m);
        db.Customers.Add(customer);
        db.Products.Add(product);
        await db.SaveChangesAsync();

        var sale = new Atlas.Domain.Sales.Sale(luna.Id, customer);
        sale.AddItem(product, 3);
        db.Sales.Add(sale);
        await db.SaveChangesAsync();

        db.ChangeTracker.Clear();
        var loaded = await db.Sales.SingleAsync();
        Assert.Equal(30m, loaded.Total);
        Assert.Single(loaded.Items);
        Assert.Equal("Pan", loaded.Items.First().ProductName);
    }
}
