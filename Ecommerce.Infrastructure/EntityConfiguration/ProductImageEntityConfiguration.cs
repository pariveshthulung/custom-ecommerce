namespace Ecommerce.Infrastructure.EntityConfiguration;

public class ProductImageEntityConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public const int ImageKeyMaxLength = 255;
    public const int AltTextMaxLength = 250;

    public void Configure(EntityTypeBuilder<ProductImage> builder)
    {
        builder.ToTable(
            nameof(ProductImage).Pluralize().Pascalize(),
            EcommerceDbContext.ECOMMERCE_SCHEMA
        );
        builder.Property(e => e.ProductId).IsRequired();
        builder.Property(e => e.Image).HasMaxLength(ImageKeyMaxLength).IsRequired();
        builder.Property(e => e.AltText).HasMaxLength(AltTextMaxLength);
        builder.Property(e => e.SortOrder).HasDefaultValue(0);
        builder.Property(e => e.IsPrimary).HasDefaultValue(false);
        builder.HasIndex(e => new { e.ProductId, e.SortOrder });

        // NoAction: SQL Server rejects a second cascade path (Product -> ProductItem -> ProductImage).
        // Product.RemoveProductItem clears the link before the variant is deleted.
        builder
            .HasOne<ProductItem>()
            .WithMany()
            .HasForeignKey(e => e.ProductItemId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
