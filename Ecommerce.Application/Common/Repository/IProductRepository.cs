namespace Ecommerce.Application.Common.Repository;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetByGuidAsync(Guid productGuid, CancellationToken cancellationToken);

    /// <summary>
    /// Loads the whole aggregate with change tracking. Use it in commands that remove children
    /// (variants, options, categories): a detached aggregate passed to Update() cannot delete them.
    /// </summary>
    Task<Product?> GetByGuidForUpdateAsync(Guid productGuid, CancellationToken cancellationToken);
    Task<IEnumerable<Product>> GetAllAsync(long storeId, CancellationToken cancellationToken);
    Task<Product> AddAsync(Product product, CancellationToken cancellationToken);
    void Update(Product product);
}

public interface IReadonlyProductRepository : IReadOnlyRepository<Product>
{
    Task<bool> ExistAsync(long id, CancellationToken cancellationToken);
    Task<bool> ExistAsync(Guid productGuid, CancellationToken cancellationToken);
    Task<bool> ExistAsync(
        Guid productGuid,
        Guid productItemGuid,
        CancellationToken cancellationToken
    );
}
