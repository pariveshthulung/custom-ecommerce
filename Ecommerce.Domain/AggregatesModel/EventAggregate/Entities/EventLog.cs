namespace Ecommerce.Domain.AggregatesModel.EventAggregate.Entities;

public class EventLog : AuditableEntity, IAggregateRoot
{
    public long AppUserId { get; set; }
    public long? StoreId { get; set; }
    public int EventTypeId { get; set; } = default!;
    public string Description { get; set; } = default!;

    public EventLog() { }

    public EventLog(int eventTypeId, string description, long appUserId, long? storeId)
    {
        EventTypeId = eventTypeId;
        Description = description;
        AppUserId = appUserId;
        AddedBy = appUserId;
        AddedOn = DateTime.UtcNow;
        IsActive = true;
        StoreId = storeId;
    }
}
