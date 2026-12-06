namespace Ecommerce.Infrastructure.EntityConfiguration;

public class EventLogEntityConfiguration : IEntityTypeConfiguration<EventLog>
{
    public void Configure(EntityTypeBuilder<EventLog> builder)
    {
        builder.ToTable(
            nameof(EventLog).Humanize().Pluralize().Pascalize(),
            EcommerceDbContext.ECOMMERCE_SCHEMA
        );
        builder.Property(x => x.Description).IsRequired().HasMaxLength(255);
        builder
            .Property(x => x.EventTypeId) // defining shadow property
            .IsRequired();

        builder
            .HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(x => x.AppUserId)
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired();
    }
}
