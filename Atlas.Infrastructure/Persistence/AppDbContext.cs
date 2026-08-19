using Atlas.Application.Abstractions;
using Atlas.Domain.Audit;
using Atlas.Domain.Authorization;
using Atlas.Domain.Catalog;
using Atlas.Domain.Common;
using Atlas.Domain.Customers;
using Atlas.Domain.Identity;
using Atlas.Domain.Sales;
using Atlas.Domain.Tenancy;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace Atlas.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext, IAppDbContext
{
    private readonly ITenantContext _tenantContext;

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    /// <summary>
    /// Tenant usado por los query filters.
    /// Si no hay tenant actual, usamos Guid.Empty para no devolver datos ajenos por accidente.
    /// </summary>
    public Guid TenantFilterId => _tenantContext.TenantId ?? Guid.Empty;

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<TenantUser> TenantUsers => Set<TenantUser>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // Explicit interface realization if needed - DbSet properties already match

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        ApplyTenantQueryFilters(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }

    private void ApplyTenantQueryFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
                continue;

            var method = typeof(AppDbContext)
                .GetMethod(nameof(SetTenantFilter), BindingFlags.NonPublic | BindingFlags.Instance)!
                .MakeGenericMethod(entityType.ClrType);

            method.Invoke(this, [modelBuilder]);
        }
    }

    private void SetTenantFilter<TEntity>(ModelBuilder modelBuilder)
        where TEntity : class, ITenantEntity
    {
        // Importante: el filtro usa una propiedad del DbContext (no una captura local estatica).
        // Asi EF reevalua el tenant en cada consulta.
        Expression<Func<TEntity, bool>> filter = entity =>
            entity.TenantId == TenantFilterId;

        modelBuilder.Entity<TEntity>().HasQueryFilter(filter);
    }
}
