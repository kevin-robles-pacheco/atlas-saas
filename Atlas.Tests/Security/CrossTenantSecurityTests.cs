using Atlas.Application.Customers;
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

namespace Atlas.Tests.Security;

/// <summary>
/// Suite de acceso cruzado: si esto falla, priorizamos el fix sobre features.
/// </summary>
public class CrossTenantSecurityTests
{
    [Fact]
    public async Task Usuario_de_luna_no_lista_clientes_de_mariscos()
    {
        await using var harness = await TestHarness.CreateAsync();

        var luna = await harness.RegisterTenant("Panaderia Luna", "luna", "ana@luna.test");
        var mariscos = await harness.RegisterTenant("Mariscos", "mariscos", "bob@mariscos.test");

        harness.SetContext(mariscos.TenantId, mariscos.AdminUserId, "bob@mariscos.test");
        await harness.CreateCustomer("Restaurante Costa");

        harness.SetContext(luna.TenantId, luna.AdminUserId, "ana@luna.test");
        var list = await harness.ListCustomers();

        Assert.DoesNotContain(list, c => c.Name == "Restaurante Costa");
        Assert.Empty(list);
    }

    [Fact]
    public async Task Permisos_de_un_tenant_no_implican_poder_en_otro()
    {
        await using var harness = await TestHarness.CreateAsync();

        var luna = await harness.RegisterTenant("Luna", "luna2", "a@luna.test");
        var mariscos = await harness.RegisterTenant("Mariscos", "mariscos2", "b@mariscos.test");

        harness.TenantContext.SetTenant(mariscos.TenantId, "mariscos2");
        harness.CurrentUser.Set(luna.AdminUserId, "a@luna.test");
        harness.Db.ChangeTracker.Clear();

        var checker = new PermissionChecker(harness.Db, harness.TenantContext, harness.CurrentUser);
        Assert.False(await checker.HasPermissionAsync(PermissionCodes.CustomersCreate));
    }

    [Fact]
    public async Task Get_by_id_no_sale_del_filtro_de_tenant()
    {
        await using var harness = await TestHarness.CreateAsync();
        var luna = await harness.RegisterTenant("Luna", "luna3", "c@luna.test");
        var mariscos = await harness.RegisterTenant("Mariscos", "mariscos3", "d@mariscos.test");

        harness.SetContext(mariscos.TenantId, mariscos.AdminUserId, "d@mariscos.test");
        var costa = await harness.CreateCustomer("Costa");

        harness.SetContext(luna.TenantId, luna.AdminUserId, "c@luna.test");

        var leaked = await harness.Db.Customers.FirstOrDefaultAsync(x => x.Id == costa.Id);
        Assert.Null(leaked);

        var viaIgnore = await harness.Db.Customers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == costa.Id);
        Assert.NotNull(viaIgnore);
    }

    private sealed class FakeCurrentUser : Atlas.Application.Abstractions.ICurrentUser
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

    private sealed class TestHarness : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly PasswordHasherService _password = new();
        private readonly AuditService _audit;

        public AppDbContext Db { get; }
        public TenantContext TenantContext { get; }
        public FakeCurrentUser CurrentUser { get; } = new();

        private TestHarness(SqliteConnection connection, AppDbContext db, TenantContext tenantContext)
        {
            _connection = connection;
            Db = db;
            TenantContext = tenantContext;
            _audit = new AuditService(db, tenantContext, CurrentUser);
        }

        public static async Task<TestHarness> CreateAsync()
        {
            var connection = new SqliteConnection("DataSource=:memory:");
            await connection.OpenAsync();

            var tenantContext = new TenantContext();
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connection)
                .Options;

            var db = new AppDbContext(options, tenantContext);
            await db.Database.EnsureCreatedAsync();

            return new TestHarness(connection, db, tenantContext);
        }

        public Task<RegisterTenantResult> RegisterTenant(string name, string slug, string email)
        {
            var handler = new RegisterTenantHandler(Db, _password, _audit);
            return handler.Handle(new RegisterTenantCommand(
                name, slug, email, "Admin", "Password1!"), CancellationToken.None);
        }

        public void SetContext(Guid tenantId, Guid userId, string email)
        {
            TenantContext.SetTenant(tenantId);
            CurrentUser.Set(userId, email);
            Db.ChangeTracker.Clear();
        }

        public Task<CustomerDto> CreateCustomer(string name) =>
            new CreateCustomerHandler(Db, TenantContext, _audit)
                .Handle(new CreateCustomerCommand(name, null), CancellationToken.None);

        public Task<IReadOnlyList<CustomerDto>> ListCustomers() =>
            new ListCustomersHandler(Db, TenantContext).Handle(CancellationToken.None);

        public async ValueTask DisposeAsync()
        {
            await Db.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
