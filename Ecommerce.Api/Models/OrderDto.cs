using Ecommerce.Application.Common.Model;
using Ecommerce.Application.Features.OrderFeature.Commands;

namespace Ecommerce.Api.Models;

public record OrderDto : IMapTo<CreateOrderCommand.Command>
{
    public IEnumerable<OrderItemModel> OrderItemModels { get; set; } = default!;
    public string? TransactionCode { get; set; }
}

public record OrderListFilterDto : QueryDto, IMapTo<OrderListFilterModel>
{
    public List<int> OrderStatusId { get; set; }
}
