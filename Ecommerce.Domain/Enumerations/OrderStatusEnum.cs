namespace Ecommerce.Domain.Enumerations;

public class OrderStatusEnum(int id, string name) : Enumeration(id, name)
{
    public static OrderStatusEnum Pending = new OrderStatusEnum(1, nameof(Pending));
    public static OrderStatusEnum Approved = new OrderStatusEnum(2, nameof(Approved));
    public static OrderStatusEnum Confirmed = new OrderStatusEnum(3, nameof(Confirmed));
    public static OrderStatusEnum Processing = new OrderStatusEnum(4, nameof(Processing));
    public static OrderStatusEnum Shipped = new OrderStatusEnum(5, nameof(Shipped));
    public static OrderStatusEnum Failed = new OrderStatusEnum(6, nameof(Failed));
    public static OrderStatusEnum Cancelled = new OrderStatusEnum(7, nameof(Cancelled));
    public static OrderStatusEnum Refunded = new OrderStatusEnum(8, nameof(Refunded));
    public static OrderStatusEnum Delivered = new OrderStatusEnum(9, nameof(Delivered));

    // public static List<OrderStatusEnum> List() =>
    //     [Pending, Approved, Confirmed, Processing, Shipped, Failed, Cancelled, Refunded, Delivered];
}
