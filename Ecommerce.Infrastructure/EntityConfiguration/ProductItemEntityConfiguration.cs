namespace Ecommerce.Infrastructure.EntityConfiguration;

public class ProductItemEntityConfiguration : IEntityTypeConfiguration<ProductItem>
{
    public const int SkuMaxLength = 100;

    public void Configure(EntityTypeBuilder<ProductItem> builder)
    {
        builder.ToTable(
            nameof(ProductItem).Pluralize().Pascalize(),
            EcommerceDbContext.ECOMMERCE_SCHEMA
        );
        builder.Property(x => x.ProductId).IsRequired();
        builder.Property(x => x.Image).HasMaxLength(255);
        builder.Property(x => x.SKU).HasMaxLength(SkuMaxLength).IsRequired();
        builder.Property(x => x.Quantity).IsRequired();
        builder.Property(x => x.Price).HasPrecision(18, 2).IsRequired();

        builder.HasIndex(x => x.SKU).IsUnique();
        builder.HasIndex(x => new { x.ProductId, x.Price });

        builder
            .HasMany(x => x.ProductConfirms)
            .WithOne()
            .HasForeignKey(x => x.ProductItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(x => x.InvarientOptionIds);
    }
}
