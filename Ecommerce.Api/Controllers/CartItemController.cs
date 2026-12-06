using Ecommerce.Application.Features.CartItemFeature.Commands;

namespace Ecommerce.Api.Controllers;

[Authorize]
public class CartItemController(IMapper mapper, ISender sender, ILogger<CartItemController> logger)
    : EcommerceControllerBase(mapper, sender)
{
    private const string _swaggerOperationTag = "CartItem";

    [HttpPost("cart/cartItem")]
    [SwaggerOperation(
        Summary = "add cart item",
        Description = "add cart item",
        OperationId = "Cart.add.cartItem",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "add cart item")]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> AddCartItem(
        CreateCartItemDto createCartItemDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var response = await Sender.Send(
                Mapper.Map<AddItemToCartCommand.Command>(createCartItemDto),
                cancellationToken
            );
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error adding cart item");
            throw;
        }
    }

    [HttpPut("cart/cartItem/{cartItemGuid:guid}/toggleCheck")]
    [SwaggerOperation(
        Summary = "toggle check of cart item",
        Description = "toggle check of cart item",
        OperationId = "Cart.toggle.cartItem",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status204NoContent, "toggle cart item")]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> ToggleCartItem(
        Guid cartItemGuid,
        bool isChecked,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var response = await Sender.Send(
                new ToggleCheckCommand.Command(cartItemGuid, isChecked),
                cancellationToken
            );
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error toggling cart item");
            throw;
        }
    }

    [HttpDelete("cart/cartItem/{cartItemGuid:guid}")]
    [SwaggerOperation(
        Summary = "remove cart item",
        Description = "remove cart item",
        OperationId = "Cart.remove.cartItem",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status204NoContent, "remove cart item")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "CartItem not found")]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> RemoveCartItem(
        Guid cartItemGuid,
        CancellationToken cancellationToken,
        bool delete = false
    )
    {
        try
        {
            var response = await Sender.Send(
                new RemoveItemFromCartCommand.Command(cartItemGuid, delete),
                cancellationToken
            );
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error removing cart item");
            throw;
        }
    }
}
