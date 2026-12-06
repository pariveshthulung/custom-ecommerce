namespace Ecommerce.Application.Features.OrderFeature.Commands;

public static class CreateOrderCommand
{
    #region Command
    public record Command(IEnumerable<OrderItemModel> OrderItemModels, string? TransactionCode)
        : ICommand<BaseResult<Response>>;
    #endregion
    #region Validation

    public class OrderItemModelValidator : AbstractValidator<OrderItemModel>
    {
        public OrderItemModelValidator(IReadonlyProductRepository readonlyProductRepository)
        {
            RuleFor(x => x.Quantity).NotEmpty().GreaterThan(0).WithMessage("Invalid quantity.");
            RuleFor(x => x.ProductId).NotEmpty().GreaterThan(0).WithMessage("Invalid product.");
            RuleFor(x => x.Price).NotEmpty().GreaterThan(0).WithMessage("Invalid price.");
            RuleFor(x => x.ProductId)
                .MustAsync(readonlyProductRepository.ExistAsync)
                .WithMessage("Product does not exist.");
        }
    }

    public class Validation : AbstractValidator<Command>
    {
        public Validation(IReadonlyProductRepository readonlyProductRepository)
        {
            RuleForEach(x => x.OrderItemModels)
                .SetValidator(new OrderItemModelValidator(readonlyProductRepository));
            RuleFor(x => x.OrderItemModels)
                .NotEmpty()
                .WithMessage("At least one order item is required.");
        }
    }
    #endregion
    #region Handler
    public class Handler(
        ILogger<Handler> logger,
        IOrderRepository orderRepository,
        ICurrentUserService currentUserService,
        IMapper mapper
    ) : ICommandHandler<Command, BaseResult<Response>>
    {
        public async Task<BaseResult<Response>> Handle(
            Command request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var order = Order.Create(
                    currentUserService.UserId,
                    DateTime.UtcNow,
                    DateTime.UtcNow,
                    request?.TransactionCode,
                    currentUserService.UserEmail,
                    currentUserService.UserId
                );
                var orderItems = request
                    .OrderItemModels.Select(x => OrderItem.Create(x.ProductId, x.Price, x.Quantity))
                    .Where(x => x is not null)
                    .ToList();
                var total = orderItems.Sum(x => x.Quantity * x.Price);
                order.AddOrderItems(orderItems);
                order.SetOrderTotal(total);
                await orderRepository.AddAsync(order, cancellationToken);
                await orderRepository.UnitOfWork.SaveEntitiesAsync();
                return BaseResult<Response>.Ok(new Response(order.Guid));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error create new order");
                throw;
            }
        }
    }
    #endregion
    #region Response
    public record Response(Guid OrderGuid);
    #endregion
}
