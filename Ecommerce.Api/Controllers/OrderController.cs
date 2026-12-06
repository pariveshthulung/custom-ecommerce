using Ecommerce.Application.Common.Model;
using Ecommerce.Application.Features.OrderFeature.Commands;
using Ecommerce.Application.Features.OrderFeature.Queries;

namespace Ecommerce.Api.Controllers;

public class OrderController(IMapper mapper, ISender sender, ILogger<OrderController> logger)
    : EcommerceControllerBase(mapper, sender)
{
    private const string _swaggerOperationTag = "Order";

    [Authorize]
    [HttpPost("order")]
    [SwaggerOperation(
        Summary = "create new order",
        Description = "create new order",
        OperationId = "Order.create",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Create new order", typeof(Guid))]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> CreateOrder(
        [FromBody] OrderDto orderDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var response = await Sender.Send(
                Mapper.Map<CreateOrderCommand.Command>(orderDto),
                cancellationToken
            );
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error create order");
            throw;
        }
    }

    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    [HttpPost("order/getOrderDetails")]
    [SwaggerOperation(
        Summary = "get all orderDetails",
        Description = "get all order details",
        OperationId = "Order.getall",
        Tags = [_swaggerOperationTag]
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "get order details")]
    [SwaggerResponse(
        StatusCodes.Status500InternalServerError,
        "Application failed to process the request"
    )]
    public async Task<IActionResult> GetAllOrderDetails(
        [FromBody] OrderListFilterModel orderListFilterDto,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var response = await Sender.Send(
                // Mapper.Map<GetAllOrderDetailsQuery.Query>(
                new GetAllOrderDetailsQuery.Query { OrderListFilterModel = orderListFilterDto, },
                cancellationToken
            );
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching order details");
            throw;
        }
    }
}
