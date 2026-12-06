namespace Ecommerce.Infrastructure.EntityConfiguration;

public class ProductConfirmEntityConfiguration : IEntityTypeConfiguration<ProductConfirm>
{
    public void Configure(EntityTypeBuilder<ProductConfirm> builder)
    {
        builder.ToTable(
            nameof(ProductConfirm).Pluralize().Pascalize(),
            EcommerceDbContext.ECOMMERCE_SCHEMA
        );
        builder.Property(x => x.ProductItemId).IsRequired();
        builder.Property(x => x.InvarientOptionId).IsRequired();

        // A variant can use each option only once.
        builder.HasIndex(x => new { x.ProductItemId, x.InvarientOptionId }).IsUnique();

        // An option in use by a variant cannot be deleted.
        builder
            .HasOne<InvarientOption>()
            .WithMany()
            .HasForeignKey(x => x.InvarientOptionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
