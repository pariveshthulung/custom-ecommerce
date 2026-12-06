namespace Ecommerce.Application.Common.Repository;

public interface ICategoryRepository : IRepository<Category>
{
    Task<Category> GetByGuidAsync(
        Guid categoryGuid,
        CancellationToken cancellationToken = default(CancellationToken)
    );

    /// <summary>
    /// Loads the category with its subcategories, attributes and options, with change tracking.
    /// Use it in every category write: removed attributes/options are only deleted when EF tracked them.
    /// </summary>
    Task<Category?> GetByGuidForUpdateAsync(Guid categoryGuid, CancellationToken cancellationToken);
    Task<IEnumerable<Category>> GetAllAsync(
        CancellationToken cancellationToken = default(CancellationToken)
    );
    Task<Category> AddAsync(
        Category category,
        CancellationToken cancellationToken = default(CancellationToken)
    );
    Task<Category> UpdateAsync(
        Category category,
        CancellationToken cancellationToken = default(CancellationToken)
    );
    void Delete(
        Category category,
        CancellationToken cancellationToken = default(CancellationToken)
    );
}

public interface IReadonlyCategoryRepository : IReadOnlyRepository<Category>
{
    Task<bool> ExistAsync(Guid categoryGuid, CancellationToken cancellationToken);
    Task<bool> InvarientExistAsync(
        Guid categoryGuid,
        Guid invarientGuid,
        CancellationToken cancellationToken
    );
    Task<bool> InvarientOptionExistAsync(
        Guid categoryGuid,
        Guid invarientGuid,
        Guid optionGuid,
        CancellationToken cancellationToken
    );
    Task<bool> HasSubCategoriesAsync(Guid categoryGuid, CancellationToken cancellationToken);

    /// <summary>True when a top-level category (not deleted) already has this name, case ignored.</summary>
    Task<bool> IsRootNameTakenAsync(string name, CancellationToken cancellationToken);

    /// <summary>
    /// True when another category under the same parent (not deleted) already has this name, case ignored.
    /// </summary>
    Task<bool> IsSiblingNameTakenAsync(
        Guid categoryGuid,
        string name,
        CancellationToken cancellationToken
    );

    /// <summary>True when a product that is not soft-deleted is linked to the category.</summary>
    Task<bool> HasProductsAsync(Guid categoryGuid, CancellationToken cancellationToken);

    /// <summary>True when any variant (deleted products included) uses one of the attribute's options.</summary>
    Task<bool> IsInvarientInUseAsync(Guid invarientGuid, CancellationToken cancellationToken);

    /// <summary>True when any variant (deleted products included) uses the option.</summary>
    Task<bool> IsOptionInUseAsync(Guid optionGuid, CancellationToken cancellationToken);

    /// <summary>All categories (not deleted) with attributes and options, untracked.</summary>
    Task<IReadOnlyList<Category>> GetAllWithInvarientsAsync(CancellationToken cancellationToken);
}
