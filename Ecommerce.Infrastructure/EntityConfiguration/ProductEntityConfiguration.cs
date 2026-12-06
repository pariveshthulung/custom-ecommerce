namespace Ecommerce.Infrastructure.EntityConfiguration;

public class ProductEntityConfiguration : IEntityTypeConfiguration<Product>
{
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 4000;

    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable(
            nameof(Product).Humanize().Pluralize().Pascalize(),
            EcommerceDbContext.ECOMMERCE_SCHEMA
        );
        builder.Property(bt => bt.IsActive).HasDefaultValue(true);
        builder.Property(bt => bt.Name).IsRequired().HasMaxLength(NameMaxLength);
        builder.Property(bt => bt.Description).IsRequired().HasMaxLength(DescriptionMaxLength);

        // Soft-deleted products are hidden from every query; use IgnoreQueryFilters() to see them.
        builder.HasQueryFilter(bt => !bt.IsDeleted);
        builder.HasIndex(bt => new { bt.StoreId, bt.IsActive, bt.IsDeleted });

        builder
            .HasMany(bt => bt.ProductImages)
            .WithOne()
            .HasForeignKey(bt => bt.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        builder
            .HasMany(bt => bt.ProductItems)
            .WithOne()
            .HasForeignKey(bt => bt.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
        builder
            .HasMany(bt => bt.ProductCategories)
            .WithOne()
            .HasForeignKey(bt => bt.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(bt => bt.CategoryIds);
    }
}
