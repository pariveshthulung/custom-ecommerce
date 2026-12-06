namespace Ecommerce.Infrastructure.Repository;

public class CategoryRepository(
    EcommerceDbContext ecommerceDbContext,
    ILogger<CategoryRepository> logger
) : ICategoryRepository
{
    public IUnitOfWork UnitOfWork => ecommerceDbContext;

    public async Task<Category> AddAsync(
        Category category,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            var entity = await ecommerceDbContext.Categories.AddAsync(category, cancellationToken);
            return entity.Entity;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error adding product");
            throw;
        }
    }

    public void Delete(Category category, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<Category> GetByGuidAsync(
        Guid categoryGuid,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            return await ecommerceDbContext
                .Categories.Include(x => x.SubCategories)
                .Include(x => x.ParentCategory)
                .Where(x => x.Guid == categoryGuid)
                .FirstOrDefaultAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting product");
            throw;
        }
    }

    public async Task<Category?> GetByGuidForUpdateAsync(
        Guid categoryGuid,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await ecommerceDbContext
                .Categories.AsTracking()
                .Include(x => x.SubCategories)
                .Include(x => x.Invarients)
                .ThenInclude(x => x.InvarientOptions)
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Guid == categoryGuid, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching category for update");
            throw;
        }
    }

    public Task<Category> UpdateAsync(
        Category category,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException();
    }
}

public class ReadonlyCategoryRepository(
    ILogger<ReadonlyCategoryRepository> logger,
    EcommerceDbContext ecommerceDbContext
) : IReadonlyCategoryRepository
{
    public async Task<bool> ExistAsync(Guid categoryGuid, CancellationToken cancellationToken)
    {
        try
        {
            return await ecommerceDbContext.Categories.AnyAsync(
                x => x.Guid == categoryGuid,
                cancellationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking category");
            throw;
        }
    }

    public async Task<bool> InvarientExistAsync(
        Guid categoryGuid,
        Guid invarientGuid,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await ecommerceDbContext.Categories.AnyAsync(
                x => x.Guid == categoryGuid && x.Invarients.Any(i => i.Guid == invarientGuid),
                cancellationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking attribute");
            throw;
        }
    }

    public async Task<bool> InvarientOptionExistAsync(
        Guid categoryGuid,
        Guid invarientGuid,
        Guid optionGuid,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await ecommerceDbContext.Categories.AnyAsync(
                x =>
                    x.Guid == categoryGuid
                    && x.Invarients.Any(i =>
                        i.Guid == invarientGuid && i.InvarientOptions.Any(o => o.Guid == optionGuid)
                    ),
                cancellationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking attribute option");
            throw;
        }
    }

    public async Task<bool> HasSubCategoriesAsync(
        Guid categoryGuid,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await ecommerceDbContext.Categories.AnyAsync(
                x => x.ParentCategory != null && x.ParentCategory.Guid == categoryGuid,
                cancellationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking subcategories");
            throw;
        }
    }

    // Comparisons with == use the database collation, which is case-insensitive (CI_AS).
    public async Task<bool> IsRootNameTakenAsync(string name, CancellationToken cancellationToken)
    {
        try
        {
            var trimmedName = name.Trim();
            return await ecommerceDbContext.Categories.AnyAsync(
                x => x.ParentCategoryId == null && x.Name == trimmedName,
                cancellationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking category name");
            throw;
        }
    }

    public async Task<bool> IsSiblingNameTakenAsync(
        Guid categoryGuid,
        string name,
        CancellationToken cancellationToken
    )
    {
        try
        {
            var trimmedName = name.Trim();
            var parentCategoryId = await ecommerceDbContext
                .Categories.Where(x => x.Guid == categoryGuid)
                .Select(x => x.ParentCategoryId)
                .FirstOrDefaultAsync(cancellationToken);
            return await ecommerceDbContext.Categories.AnyAsync(
                x =>
                    x.Guid != categoryGuid
                    && x.ParentCategoryId == parentCategoryId
                    && x.Name == trimmedName,
                cancellationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking category name");
            throw;
        }
    }

    public async Task<bool> HasProductsAsync(Guid categoryGuid, CancellationToken cancellationToken)
    {
        try
        {
            // Products has the soft-delete query filter, so deleted products do not count.
            return await ecommerceDbContext.Products.AnyAsync(
                p =>
                    p.ProductCategories.Any(pc =>
                        ecommerceDbContext.Categories.Any(c =>
                            c.Guid == categoryGuid && c.Id == pc.CategoryId
                        )
                    ),
                cancellationToken
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking category products");
            throw;
        }
    }

    public async Task<bool> IsInvarientInUseAsync(
        Guid invarientGuid,
        CancellationToken cancellationToken
    )
    {
        try
        {
            // ProductConfirms has no query filter: variants of soft-deleted products still hold
            // the Restrict foreign key, so they count as uses.
            return await ecommerceDbContext
                .ProductConfirms.Join(
                    ecommerceDbContext.InvarientOptions,
                    pc => pc.InvarientOptionId,
                    o => o.Id,
                    (pc, o) => o.InvarientId
                )
                .Join(
                    ecommerceDbContext.Invarients.Where(i => i.Guid == invarientGuid),
                    invarientId => invarientId,
                    i => i.Id,
                    (invarientId, i) => i.Id
                )
                .AnyAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking attribute usage");
            throw;
        }
    }

    public async Task<bool> IsOptionInUseAsync(Guid optionGuid, CancellationToken cancellationToken)
    {
        try
        {
            return await ecommerceDbContext
                .ProductConfirms.Join(
                    ecommerceDbContext.InvarientOptions.Where(o => o.Guid == optionGuid),
                    pc => pc.InvarientOptionId,
                    o => o.Id,
                    (pc, o) => o.Id
                )
                .AnyAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking option usage");
            throw;
        }
    }

    public async Task<IReadOnlyList<Category>> GetAllWithInvarientsAsync(
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await ecommerceDbContext
                .Categories.AsNoTracking()
                .Include(x => x.Invarients)
                .ThenInclude(x => x.InvarientOptions)
                .AsSplitQuery()
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching category tree");
            throw;
        }
    }
}
