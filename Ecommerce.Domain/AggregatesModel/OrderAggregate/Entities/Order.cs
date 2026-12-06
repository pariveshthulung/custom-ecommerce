using Ecommerce.Domain.AggregatesModel.OrderAggregate.Events;
using Ecommerce.Domain.Enumerations;

namespace Ecommerce.Domain.AggregatesModel.OrderAggregate.Entities;

public class Order : Entity, IAggregateRoot
{
    public decimal OrderTotal { get; private set; }
    public long AppUserId { get; private set; }
    public DateTime OrderedDate { get; private set; }
    public DateTime? PaymentDate { get; private set; }
    public string? TransactionCode { get; private set; }
    private List<OrderItem> _orderItems = [];
    public int OrderStatusId { get; set; }
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    protected Order() { }

    private Order(
        long appUserId,
        DateTime orderDate,
        DateTime? paymentDate,
        string? transactionCode,
        string email,
        long userId
    )
    {
        AppUserId = Guard.Against.NegativeOrZero(appUserId);
        OrderedDate = orderDate;
        PaymentDate = paymentDate;
        TransactionCode = transactionCode;
        OrderStatusId = OrderStatusEnum.Pending.Id;
        //need to fic total order in event
        AddDomainEvent(new OrderCreatedEvent(email, this.OrderTotal, userId));
    }

    public static Order Create(
        long customerId,
        DateTime orderDate,
        DateTime? paymentDate,
        string? transactionCode,
        string email,
        long userId
    ) => new(customerId, orderDate, paymentDate, transactionCode, email, userId);

    public void AddOrderItems(IEnumerable<OrderItem> orderItems)
    {
        _orderItems.AddRange(orderItems);
    }

    public void SetOrderTotal(decimal total) => OrderTotal = total;
}
