namespace Ecommerce.Domain.AggregatesModel.ProductAggregate.Entities;

public class ProductImage : Entity
{
    public long ProductId { get; private set; }

    /// <summary>Storage key of the image file (not a full URL).</summary>
    public string Image { get; private set; } = default!;
    public int SortOrder { get; private set; }
    public bool IsPrimary { get; private set; }
    public string? AltText { get; private set; }

    /// <summary>Optional variant this image shows, e.g. the red shirt photo.</summary>
    public long? ProductItemId { get; private set; }

    private ProductImage() { }

    private ProductImage(string image, int sortOrder, bool isPrimary, string? altText, long? productItemId)
    {
        Image = Guard.Against.NullOrWhiteSpace(image);
        SortOrder = Guard.Against.Negative(sortOrder);
        IsPrimary = isPrimary;
        AltText = altText;
        ProductItemId = productItemId;
    }

    public static ProductImage Create(
        string image,
        int sortOrder,
        bool isPrimary = false,
        string? altText = null,
        long? productItemId = null
    ) => new(image, sortOrder, isPrimary, altText, productItemId);

    internal void SetSortOrder(int sortOrder) => SortOrder = Guard.Against.Negative(sortOrder);

    internal void SetPrimary(bool isPrimary) => IsPrimary = isPrimary;

    internal void ClearProductItem() => ProductItemId = null;
}
