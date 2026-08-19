using Atlas.Application.Abstractions;
using Atlas.Application.Common;
using Atlas.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Application.Customers;

public sealed record CreateCustomerCommand(string Name, string? Email);
public sealed record CustomerDto(Guid Id, string Name, string? Email, DateTimeOffset CreatedAt);

public sealed class CreateCustomerHandler
{
    private readonly IAppDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly IAuditService _audit;

    public CreateCustomerHandler(IAppDbContext db, ITenantContext tenantContext, IAuditService audit)
    {
        _db = db;
        _tenantContext = tenantContext;
        _audit = audit;
    }

    public async Task<CustomerDto> Handle(CreateCustomerCommand command, CancellationToken ct)
    {
        var tenantId = TenantGuard.RequireTenant(_tenantContext);

        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ValidationException("El nombre del cliente es obligatorio.");

        var customer = new Customer(tenantId, command.Name, command.Email);
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync(ct);

        await _audit.WriteAsync("customer.created", nameof(Customer), customer.Id, customer.Name, ct);

        return new CustomerDto(customer.Id, customer.Name, customer.Email, customer.CreatedAt);
    }
}

public sealed class ListCustomersHandler
{
    private readonly IAppDbContext _db;
    private readonly ITenantContext _tenantContext;

    public ListCustomersHandler(IAppDbContext db, ITenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<CustomerDto>> Handle(CancellationToken ct)
    {
        TenantGuard.RequireTenant(_tenantContext);

        return await _db.Customers
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new CustomerDto(x.Id, x.Name, x.Email, x.CreatedAt))
            .ToListAsync(ct);
    }
}
