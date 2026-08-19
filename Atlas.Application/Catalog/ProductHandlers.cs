using Atlas.Application.Abstractions;
using Atlas.Application.Common;
using Atlas.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace Atlas.Application.Catalog;

public sealed record CreateProductCommand(string Name, string Sku, decimal Price);
public sealed record ProductDto(Guid Id, string Name, string Sku, decimal Price, bool IsActive);

public sealed class CreateProductHandler
{
    private readonly IAppDbContext _db;
    private readonly ITenantContext _tenantContext;
    private readonly IAuditService _audit;

    public CreateProductHandler(IAppDbContext db, ITenantContext tenantContext, IAuditService audit)
    {
        _db = db;
        _tenantContext = tenantContext;
        _audit = audit;
    }

    public async Task<ProductDto> Handle(CreateProductCommand command, CancellationToken ct)
    {
        var tenantId = TenantGuard.RequireTenant(_tenantContext);

        var sku = command.Sku.Trim().ToUpperInvariant();
        var exists = await _db.Products.AnyAsync(x => x.Sku == sku, ct);
        if (exists)
            throw new ConflictException($"Ya existe un producto con SKU '{sku}' en este tenant.");

        var product = new Product(tenantId, command.Name, command.Sku, command.Price);
        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);

        await _audit.WriteAsync("product.created", nameof(Product), product.Id, product.Sku, ct);

        return new ProductDto(product.Id, product.Name, product.Sku, product.Price, product.IsActive);
    }
}

public sealed class ListProductsHandler
{
    private readonly IAppDbContext _db;
    private readonly ITenantContext _tenantContext;

    public ListProductsHandler(IAppDbContext db, ITenantContext tenantContext)
    {
        _db = db;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<ProductDto>> Handle(CancellationToken ct)
    {
        TenantGuard.RequireTenant(_tenantContext);

        return await _db.Products
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new ProductDto(x.Id, x.Name, x.Sku, x.Price, x.IsActive))
            .ToListAsync(ct);
    }
}
