using Ecommerce.Application.Features.CartItemFeature.Commands;

namespace Ecommerce.Api.Models;

public record RemoveCartItemDto : IMapTo<RemoveItemFromCartCommand.Command>
{
    public Guid CartItemGuid { get; set; }
    public bool Delete { get; set; }
}

public record CreateCartItemDto : IMapTo<AddItemToCartCommand.Command>
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
