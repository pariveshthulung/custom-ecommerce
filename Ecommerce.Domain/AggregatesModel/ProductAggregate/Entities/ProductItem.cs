namespace Ecommerce.Domain.AggregatesModel.ProductAggregate.Entities;

/// <summary>
/// A sellable variant of a product with its own SKU, price and stock,
/// defined by its option combination (<see cref="ProductConfirms"/>).
/// </summary>
public class ProductItem : Entity
{
    public long ProductId { get; private set; }

    /// <summary>Legacy single image; product images live in ProductImage.</summary>
    public string? Image { get; private set; }
    public string SKU { get; private set; } = default!;
    public int Quantity { get; private set; }
    public decimal Price { get; private set; }

    private readonly List<ProductConfirm> _productConfirms = [];
    public IReadOnlyCollection<ProductConfirm> ProductConfirms => _productConfirms.AsReadOnly();

    public IReadOnlySet<long> InvarientOptionIds =>
        _productConfirms.Select(x => x.InvarientOptionId).ToHashSet();

    protected ProductItem() { }

    private ProductItem(string? image, string sku, int quantity, decimal price)
    {
        SetDetails(image, sku, quantity, price);
    }

    /// <summary>
    /// Creates a variant. Add it through <see cref="Product.AddProductItem"/> so the
    /// product can check that SKU and option combination are unique.
    /// </summary>
    public static ProductItem Create(
        string? image,
        string sku,
        int quantity,
        decimal price,
        IEnumerable<long>? invarientOptionIds = null
    )
    {
        var productItem = new ProductItem(image, sku, quantity, price);
        productItem.SetOptions(invarientOptionIds ?? []);
        return productItem;
    }

    public void UpdateProductItem(string? image, string sku, int quantity, decimal price) =>
        SetDetails(image, sku, quantity, price);

    /// <summary>Replaces the option combination. Use <see cref="Product.ChangeProductItemOptions"/>.</summary>
    internal void SetOptions(IEnumerable<long> invarientOptionIds)
    {
        var requested = invarientOptionIds.ToHashSet();
        foreach (var id in requested)
            Guard.Against.NegativeOrZero(id, nameof(invarientOptionIds));

        _productConfirms.RemoveAll(x => !requested.Contains(x.InvarientOptionId));
        var existing = InvarientOptionIds;
        _productConfirms.AddRange(
            requested.Where(id => !existing.Contains(id)).Select(id => new ProductConfirm(id))
        );
    }

    internal bool HasSameOptionsAs(IReadOnlySet<long> invarientOptionIds) =>
        invarientOptionIds.Count > 0 && InvarientOptionIds.SetEquals(invarientOptionIds);

    private void SetDetails(string? image, string sku, int quantity, decimal price)
    {
        Image = string.IsNullOrWhiteSpace(image) ? null : image;
        SKU = Guard.Against.NullOrWhiteSpace(sku).Trim();
        Quantity = Guard.Against.Negative(quantity);
        Price = Guard.Against.NegativeOrZero(price);
    }
}
