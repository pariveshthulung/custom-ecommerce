using Ecommerce.Domain.AggregatesModel.StoreAggregate.Events;

namespace Ecommerce.Domain.AggregatesModel.StoreAggregate.Entities;

public class Store : AuditableEntity, IAggregateRoot, IHasDomainEvents
{
    public int MaxUser { get; private set; }
    public string StoreName { get; set; } = default!;

    private List<long> _usersIds = [];
    public IReadOnlyCollection<long> UsersIds => _usersIds.AsReadOnly();
    public new long? AddedBy { get; set; }
    public new DateTime? AddedOn { get; set; }

    private Store() { }

    public Store(string storeName, long userId)
    {
        StoreName = Guard.Against.NullOrWhiteSpace(storeName);
        MaxUser = 3;
        IsActive = true;
        _usersIds.Add(userId);
        AddDomainEvent(new StoreCreatedEvent(userId, this.Guid));
    }

    public void AddUser(long userId)
    {
        if (!_usersIds.Contains(userId))
            _usersIds.Add(userId);
    }

    public void Update(string storeName, long appUserId, string userEmail)
    {
        var OldName = StoreName;
        StoreName = storeName;
        AddDomainEvent(new StoreUpdatedEvent(appUserId, userEmail, OldName, this.StoreName));
    }
}
