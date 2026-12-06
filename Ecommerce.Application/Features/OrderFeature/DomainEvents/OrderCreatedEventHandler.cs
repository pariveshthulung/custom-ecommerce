using Ecommerce.Domain.AggregatesModel.OrderAggregate.Events;

namespace Ecommerce.Application.Features.OrderFeature.DomainEvents;

public class OrderCreatedEventHandler(
    ILogRepository logRepository,
    ILogger<OrderCreatedEventHandler> logger
)
    : EcommerceDomainEventBaseHandler<OrderCreatedEventHandler, OrderCreatedEvent>(
        logRepository,
        logger
    )
{
    public override async Task<EventLog> CreateLog(CancellationToken cancellationToken)
    {
        try
        {
            var description = $"{Notification.Email} placed an order of {Notification.OrderTotal}";
            var eventLog = new EventLog(
                EventType.OrderCreated.Id,
                description,
                Notification.UserId,
                null
            );
            return eventLog;
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
