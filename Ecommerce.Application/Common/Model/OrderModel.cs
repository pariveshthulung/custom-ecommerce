namespace Ecommerce.Application.Common.Model;

public record OrderItemModel
{
    public long ProductId { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public record OrderListFilterModel : QueryModel
{
    public List<int> OrderStatusId { get; set; }
}

public record OrderDetails
{
    public long OrderId { get; set; }
    public Guid OrderGuid { get; set; }
    public string CustomerName { get; set; } = default!;
    public string ProductName { get; set; } = default!;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    // public OrderStatusEnum? OrderStatus { get; set; }
}
