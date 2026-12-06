namespace Ecommerce.Domain.AggregatesModel.ProductAggregate.Entities;

/// <summary>
/// Many-to-many link between a product and a category. Owned by the Product aggregate,
/// which only holds the category id (Category is a separate aggregate).
/// </summary>
public class ProductCategory
{
    public long ProductId { get; private set; }
    public long CategoryId { get; private set; }

    private ProductCategory() { }

    internal ProductCategory(long categoryId)
    {
        CategoryId = Guard.Against.NegativeOrZero(categoryId);
    }
}
