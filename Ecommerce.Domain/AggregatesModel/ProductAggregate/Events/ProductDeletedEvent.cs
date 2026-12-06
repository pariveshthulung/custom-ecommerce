namespace Ecommerce.Domain.AggregatesModel.ProductAggregate.Events;

public record ProductDeletedEvent(string ProductName, string UserEmail, long UserId, long StoreId)
    : INotification;
