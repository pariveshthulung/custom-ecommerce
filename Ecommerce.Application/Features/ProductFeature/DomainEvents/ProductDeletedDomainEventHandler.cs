using Ecommerce.Domain.AggregatesModel.ProductAggregate.Events;

namespace Ecommerce.Application.Features.ProductFeature.DomainEvents;

public class ProductDeletedDomainEventHandler(
    ILogger<ProductDeletedDomainEventHandler> logger,
    ILogRepository logRepository
)
    : EcommerceDomainEventBaseHandler<ProductDeletedDomainEventHandler, ProductDeletedEvent>(
        logRepository,
        logger
    )
{
    public override Task<EventLog> CreateLog(CancellationToken cancellationToken)
    {
        var description =
            $"Product deleted: {Notification.UserEmail} deleted product {Notification.ProductName}";
        var eventLog = new EventLog(
            EventType.ProductDeleted.Id,
            description,
            Notification.UserId,
            Notification.StoreId
        );
        return Task.FromResult(eventLog);
    }
}
