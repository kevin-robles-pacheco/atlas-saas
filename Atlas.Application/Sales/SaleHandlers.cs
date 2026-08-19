using Atlas.Application.Abstractions;
using Atlas.Application.Common;
using Atlas.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Application.Sales;

public sealed record SaleItemInput(Guid ProductId, int Quantity);
public sealed record CreateSaleCommand(Guid CustomerId, IReadOnlyList<SaleItemInput> Items);
public sealed record SaleItemDto(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);
public sealed record SaleDto(Guid Id, Guid CustomerId, string Status, decimal Total, DateTimeOffset CreatedAt, IReadOnlyList<SaleItemDto> Items);

public sealed class CreateSaleHandler
{
    private readonly IAppDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly IAuditService _audit;

    public CreateSaleHandler(IAppDbContext db, ITenantContext tenantContext, IAuditService audit)
    {
        _db = db;
        _tenantContext = tenantContext;
        _audit = audit;
    }

    public async Task<SaleDto> Handle(CreateSaleCommand command, CancellationToken ct)
    {
        var tenantId = TenantGuard.RequireTenant(_tenantContext);

        if (command.Items is null || command.Items.Count == 0)
            throw new ValidationException("La venta debe tener al menos un item.");

        var customer = await _db.Customers.FirstOrDefaultAsync(x => x.Id == command.CustomerId, ct)
            ?? throw new NotFoundException("Cliente no encontrado en el tenant actual.");

        var sale = new Sale(tenantId, customer);

        foreach (var item in command.Items)
        {
            var product = await _db.Products.FirstOrDefaultAsync(x => x.Id == item.ProductId, ct)
                ?? throw new NotFoundException($"Producto {item.ProductId} no encontrado en el tenant actual.");

            sale.AddItem(product, item.Quantity);
        }

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync(ct);

        await _audit.WriteAsync("sale.created", nameof(Sale), sale.Id, $"total={sale.Total}", ct);

        return ToDto(sale);
    }

    private static SaleDto ToDto(Sale sale) =>
        new(
            sale.Id,
            sale.CustomerId,
            sale.Status.ToString(),
            sale.Total,
            sale.CreatedAt,
            sale.Items.Select(i => new SaleItemDto(
                i.ProductId,
                i.ProductName,
                i.Quantity,
                i.UnitPrice,
                i.LineTotal)).ToList());
}

public sealed class ListSalesHandler
{
    private readonly IAppDbContext _db;
    private readonly ITenantContext _tenantContext;

    public ListSalesHandler(IAppDbContext db, ITenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<SaleDto>> Handle(CancellationToken ct)
    {
        TenantGuard.RequireTenant(_tenantContext);

        var sales = await _db.Sales
            .AsNoTracking()
            .ToListAsync(ct);

        return sales
            .OrderByDescending(x => x.CreatedAt)
            .Select(sale => new SaleDto(
            sale.Id,
            sale.CustomerId,
            sale.Status.ToString(),
            sale.Total,
            sale.CreatedAt,
            sale.Items.Select(i => new SaleItemDto(
                i.ProductId,
                i.ProductName,
                i.Quantity,
                i.UnitPrice,
                i.LineTotal)).ToList())).ToList();
    }
}
