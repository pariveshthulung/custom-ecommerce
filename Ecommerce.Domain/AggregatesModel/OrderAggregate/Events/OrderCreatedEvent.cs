namespace Ecommerce.Domain.AggregatesModel.OrderAggregate.Events;

public record OrderCreatedEvent(string Email, decimal OrderTotal, long UserId) : INotification;
