using Atlas.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Atlas.Infrastructure.Persistence.Configurations;

public sealed class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("sales");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TenantId).IsRequired();
        builder.Property(x => x.CustomerId).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.Total).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => new { x.TenantId, x.CustomerId });

        // La coleccion publica es IReadOnly; EF usa el campo privado _items.
        builder.Ignore(x => x.Items);

        builder.OwnsMany<SaleItem>("_items", item =>
        {
            item.ToTable("sale_items");
            item.WithOwner().HasForeignKey("SaleId");
            item.HasKey(x => x.Id);

            item.Property(x => x.ProductId).IsRequired();
            item.Property(x => x.ProductName).HasMaxLength(200).IsRequired();
            item.Property(x => x.Quantity).IsRequired();
            item.Property(x => x.UnitPrice).HasPrecision(18, 2).IsRequired();
            item.Ignore(x => x.LineTotal);

            item.HasIndex("SaleId");
        });

        builder.Navigation("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
