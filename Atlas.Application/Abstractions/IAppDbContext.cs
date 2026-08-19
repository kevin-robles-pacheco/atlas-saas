using Atlas.Domain.Audit;
using Atlas.Domain.Authorization;
using Atlas.Domain.Catalog;
using Atlas.Domain.Customers;
using Atlas.Domain.Identity;
using Atlas.Domain.Sales;
using Atlas.Domain.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Application.Abstractions;

/// <summary>
/// Puerto de persistencia. AppDbContext lo implementa en Infrastructure.
/// </summary>
public interface IAppDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<User> Users { get; }
    DbSet<TenantUser> TenantUsers { get; }
    DbSet<Permission> Permissions { get; }
    DbSet<Role> Roles { get; }
    DbSet<UserRole> UserRoles { get; }
    DbSet<Customer> Customers { get; }
    DbSet<Product> Products { get; }
    DbSet<Sale> Sales { get; }
    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
