using Ecommerce.Application.Features.CartFeature.Query;

namespace Ecommerce.Api.Controllers;

[Authorize]
public class CartController(IMapper mapper, ISender sender, ILogger<CartController> logger)
    : EcommerceControllerBase(mapper, sender)
{
    private const string _swaggerOperationTag = "Cart";

    [HttpGet("cart")]
    [SwaggerOperation(
        Summary = "Get cart",
        Description = "Get current user cart",
        OperationId = "Cart.get.cart",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Get current user cart")]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Cart not found")]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> GetCart(CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetCartQuery.Query();
            var response = await Sender.Send(query, cancellationToken);
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching cart");
            throw;
        }
    }
}
