using System.Linq.Expressions;
using Ecommerce.Application.Common.Model;
using Ecommerce.Shared.Helper;

namespace Ecommerce.Infrastructure.Repository;

public class OrderRepository(EcommerceDbContext ecommerceDbContext, ILogger<OrderRepository> logger)
    : IOrderRepository
{
    public IUnitOfWork UnitOfWork => ecommerceDbContext;

    public async Task<Order> AddAsync(Order order, CancellationToken cancellationToken)
    {
        try
        {
            var entity = await ecommerceDbContext.Orders.AddAsync(order, cancellationToken);
            return entity.Entity;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating order");
            throw;
        }
    }

    public void Delete(Order order)
    {
        try
        {
            ecommerceDbContext.Orders.Remove(order);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting order");
            throw;
        }
    }

    public async Task<IEnumerable<Order>> GetAllAsync(
        long userId,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await ecommerceDbContext
                .Orders.Where(x => x.AppUserId == userId)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating order");
            throw;
        }
    }

    public async Task<PagedList<OrderDetails>> GetAllAsync(
        OrderListFilterModel filter,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var query =
                from order in ecommerceDbContext.Orders
                join customer in ecommerceDbContext.AppUsers on order.AppUserId equals customer.Id
                join orderItem in ecommerceDbContext.OrderItems on order.Id equals orderItem.OrderId
                join product in ecommerceDbContext.Products on orderItem.ProductId equals product.Id
                select new OrderDetails
                {
                    OrderId = order.Id,
                    OrderGuid = order.Guid,
                    CustomerName = customer.FullName,
                    ProductName = product.Name,
                    Quantity = orderItem.Quantity,
                    Price = orderItem.Price,
                    // OrderStatus = Enumeration.FromValue<OrderStatusEnum>(order.OrderStatusId)
                };
            var query2 = await (
                from order in ecommerceDbContext.Orders
                join customer in ecommerceDbContext.AppUsers on order.AppUserId equals customer.Id
                join orderItem in ecommerceDbContext.OrderItems on order.Id equals orderItem.OrderId
                join product in ecommerceDbContext.Products on orderItem.ProductId equals product.Id
                select new OrderDetails
                {
                    OrderId = order.Id,
                    OrderGuid = order.Guid,
                    CustomerName = customer.FullName,
                    ProductName = product.Name,
                    Quantity = orderItem.Quantity,
                    Price = orderItem.Price,
                    // OrderStatus = Enumeration.FromValue<OrderStatusEnum>(order.OrderStatusId)
                }
            ).ToListAsync();
            var data = await query.ToListAsync(cancellationToken: cancellationToken);

            // if (filter.OrderStatusId is not null)
            // {
            //     query = query.Where(x => filter.OrderStatusId.Contains(x.OrderStatus.Id));
            // }
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                query = query.Where(x =>
                    x.CustomerName.Contains(filter.SearchTerm)
                    || x.ProductName.Contains(filter.SearchTerm)
                );
            }
            Expression<Func<OrderDetails, object>> keySelector = filter.SortColumn?.ToLower() switch
            {
                "customername" => orderDetail => orderDetail.CustomerName,
                "productname" => orderDetail => orderDetail.ProductName,
                _ => orderDetail => orderDetail.OrderId,
            };

            if (filter.SortOrder?.ToLower() == "desc")
            {
                query = query.OrderByDescending(keySelector);
            }
            else
            {
                query = query.OrderBy(keySelector);
            }

            var pagedList = await PagedList<OrderDetails>.CreateAsync(
                query,
                filter.PageNumber,
                filter.PageSize
            );

            return pagedList;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching order");
            throw;
        }
    }

    public async Task<Order?> GetByGuidAsync(Guid orderGuid, CancellationToken cancellationToken)
    {
        try
        {
            return await ecommerceDbContext
                .Orders.Include(x => x.OrderItems)
                .FirstOrDefaultAsync(x => x.Guid == orderGuid, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting order");
            throw;
        }
    }

    public void Update(Order order)
    {
        try
        {
            ecommerceDbContext.Orders.Update(order);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating order");
            throw;
        }
    }
}
