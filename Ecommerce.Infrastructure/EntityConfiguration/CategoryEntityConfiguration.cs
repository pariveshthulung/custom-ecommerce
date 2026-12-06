namespace Ecommerce.Infrastructure.EntityConfiguration;

public class CategoryEntityConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable(
            nameof(Category).Pluralize().Pascalize(),
            EcommerceDbContext.ECOMMERCE_SCHEMA
        );
        builder.Property(e => e.Name).IsRequired().HasMaxLength(Category.NameMaxLength);
        // Soft delete (Category.Delete). Deleted categories are hidden everywhere, including Include().
        builder.HasQueryFilter(e => !e.IsDeleted);
        // Names are unique among live siblings. SQL Server treats NULLs as equal in a unique index,
        // so this also covers top-level categories (ParentCategoryId NULL). Deleted names can be reused.
        builder
            .HasIndex(e => new { e.ParentCategoryId, e.Name })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
        builder
            .HasMany(e => e.Invarients)
            .WithOne()
            .HasForeignKey(e => e.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
