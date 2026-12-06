namespace Ecommerce.Domain.AggregatesModel.OrderAggregate.Entities;

public class OrderItem : Entity
{
    public long OrderId { get; private set; }
    public long ProductId { get; private set; }
    public decimal Price { get; private set; }
    public int Quantity { get; private set; }

    public OrderItem(long productId, decimal price, int quantity)
    {
        Price = Guard.Against.NegativeOrZero(price);
        ProductId = Guard.Against.NegativeOrZero(productId);
        Quantity = Guard.Against.NegativeOrZero(quantity);
    }

    public static OrderItem Create(long productId, decimal price, int quantity) =>
        new(productId, price, quantity);
}
