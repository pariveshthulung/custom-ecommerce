using Ecommerce.Shared.Helper;

namespace Ecommerce.Application.Features.OrderFeature.Queries;

public static class GetAllOrderDetailsQuery
{
    #region Query
    public record Query : IQuery<BaseResult<Response>>
    {
        public OrderListFilterModel OrderListFilterModel { get; set; }
    }
    #endregion
    #region Validation
    public class Validation : AbstractValidator<Query>
    {
        public Validation()
        {
            RuleFor(x => x.OrderListFilterModel.PageNumber)
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage("Invalid page number");
            RuleFor(x => x.OrderListFilterModel.PageSize)
                .NotEmpty()
                .GreaterThan(0)
                .WithMessage("Invalid page size");
        }
    }
    #endregion
    #region Handler
    public class Handler(IOrderRepository orderRepository, ILogger<Handler> logger)
        : IQueryHandler<Query, BaseResult<Response>>
    {
        public async Task<BaseResult<Response>> Handle(
            Query request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var orderdetails = await orderRepository.GetAllAsync(
                    request.OrderListFilterModel,
                    cancellationToken
                );

                return BaseResult<Response>.Ok(new Response(orderdetails));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching Order.");
                throw;
            }
        }
    }
    #endregion
    #region Response
    public record Response(PagedList<OrderDetails> PagedList);
    #endregion
}
