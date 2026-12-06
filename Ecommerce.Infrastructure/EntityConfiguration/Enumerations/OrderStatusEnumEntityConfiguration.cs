namespace Ecommerce.Infrastructure.EntityConfiguration.Enumerations;

public class OrderStatusEnumEntityConfiguration : IEntityTypeConfiguration<OrderStatusEnum>
{
    public void Configure(EntityTypeBuilder<OrderStatusEnum> builder)
    {
        builder.ToTable(
            nameof(OrderStatusEnum).Pluralize().Pascalize(),
            EcommerceDbContext.ECOMMERCE_SCHEMA
        );
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever().IsRequired();

        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
    }
}
