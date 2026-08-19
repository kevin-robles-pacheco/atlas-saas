using Atlas.Application.Abstractions;
using Atlas.Application.Catalog;
using Atlas.Application.Customers;
using Atlas.Application.Identity;
using Atlas.Application.Sales;
using Atlas.Application.Tenancy;
using Atlas.Domain.Authorization;
using Atlas.Infrastructure.Audit;
using Atlas.Infrastructure.Authorization;
using Atlas.Infrastructure.Identity;
using Atlas.Infrastructure.Multitenancy;
using Atlas.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Atlas.Tests.Application;

public class TenantFlowTests
{
    [Fact]
    public async Task Flujo_completo_tenant_cliente_producto_venta()
    {
        await using var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var tenantContext = new TenantContext();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new AppDbContext(options, tenantContext);
        await db.Database.EnsureCreatedAsync();

        var currentUser = new FakeCurrentUser();
        var password = new PasswordHasherService();
        var jwt = new JwtTokenService(Options.Create(new JwtOptions()));
        var audit = new AuditService(db, tenantContext, currentUser);

        var register = new RegisterTenantHandler(db, password, audit);
        var registered = await register.Handle(new RegisterTenantCommand(
            "Panaderia Luna",
            "luna",
            "ana@luna.test",
            "Ana Admin",
            "Password1!"), CancellationToken.None);

        var login = new LoginHandler(db, password, jwt, audit);
        var session = await login.Handle(new LoginCommand("ana@luna.test", "Password1!"), CancellationToken.None);
        Assert.NotEmpty(session.AccessToken);
        Assert.Contains(session.Tenants, t => t.TenantId == registered.TenantId);

        tenantContext.SetTenant(registered.TenantId, "luna");
        currentUser.Set(registered.AdminUserId, registered.AdminEmail);

        var permissionChecker = new PermissionChecker(db, tenantContext, currentUser);
        Assert.True(await permissionChecker.HasPermissionAsync(PermissionCodes.CustomersCreate));

        var customer = await new CreateCustomerHandler(db, tenantContext, audit)
            .Handle(new CreateCustomerCommand("Sra. Ana", "ana.cliente@test.com"), CancellationToken.None);

        var product = await new CreateProductHandler(db, tenantContext, audit)
            .Handle(new CreateProductCommand("Pan de caja", "PAN-01", 10m), CancellationToken.None);

        var sale = await new CreateSaleHandler(db, tenantContext, audit)
            .Handle(new CreateSaleCommand(customer.Id, [new SaleItemInput(product.Id, 3)]), CancellationToken.None);

        Assert.Equal(30m, sale.Total);

        var customers = await new ListCustomersHandler(db, tenantContext).Handle(CancellationToken.None);
        Assert.Single(customers);

        var sales = await new ListSalesHandler(db, tenantContext).Handle(CancellationToken.None);
        Assert.Single(sales);
    }

    private sealed class FakeCurrentUser : ICurrentUser
    {
        public Guid? UserId { get; private set; }
        public string? Email { get; private set; }
        public bool IsAuthenticated => UserId.HasValue;

        public void Set(Guid userId, string email)
        {
            UserId = userId;
            Email = email;
        }
    }
}
