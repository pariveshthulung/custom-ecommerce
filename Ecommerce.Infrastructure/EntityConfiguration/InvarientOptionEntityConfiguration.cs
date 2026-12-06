namespace Ecommerce.Infrastructure.EntityConfiguration;

public class InvarientOptionEntityConfiguration : IEntityTypeConfiguration<InvarientOption>
{
    public void Configure(EntityTypeBuilder<InvarientOption> builder)
    {
        builder.ToTable(
            nameof(InvarientOption).Pluralize().Pascalize(),
            EcommerceDbContext.ECOMMERCE_SCHEMA
        );
        builder.Property(e => e.Value).IsRequired().HasMaxLength(InvarientOption.ValueMaxLength);
        // Backs Invarient.AddOption: the default SQL Server collation is case-insensitive, like the domain check.
        builder.HasIndex(e => new { e.InvarientId, e.Value }).IsUnique();
        builder.Property(e => e.InvarientId).IsRequired();
    }
}
