namespace Ecommerce.Domain.AggregatesModel.CartAggregate.Entities;

public class Cart : AuditableEntity, IAggregateRoot
{
    public long AppUserId { get; private set; }
    private List<CartItem> _cartItems = [];
    public IReadOnlyCollection<CartItem> CartItems => _cartItems.AsReadOnly();

    public Cart(long appUserId)
    {
        AppUserId = appUserId;
    }

    public static Cart Create(long AppUserId) => new(AppUserId);

    public void AddCartItem(CartItem cartItem) => _cartItems.Add(cartItem);

    public void ClearCart() => _cartItems.Clear();

    public void RemoveCartItem(CartItem cartItem) => _cartItems.Remove(cartItem);
}
