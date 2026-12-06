using Ecommerce.Shared.Helper;

namespace Ecommerce.Application.Common.Repository;

public interface IOrderRepository : IRepository<Order>
{
    Task<IEnumerable<Order>> GetAllAsync(long userId, CancellationToken cancellationToken);
    Task<PagedList<OrderDetails>> GetAllAsync(
        OrderListFilterModel filter,
        CancellationToken cancellationToken
    );
    Task<Order?> GetByGuidAsync(Guid orderGuid, CancellationToken cancellationToken);
    Task<Order> AddAsync(Order order, CancellationToken cancellationToken);
    void Update(Order order);
    void Delete(Order order);
}

public interface IOrderReadOnlyRepository : IReadOnlyRepository<Order>
{
    Task<bool> ExistAsync(Guid orderGuid, CancellationToken cancellationToken);
    Task<bool> ExistAsync(Guid orderGuid, long productId, CancellationToken cancellationToken);
}
