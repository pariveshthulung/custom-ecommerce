using Ecommerce.Domain.AggregatesModel.ProductAggregate.Events;

namespace Ecommerce.Domain.AggregatesModel.ProductAggregate.Entities;

public class Product : AuditableEntity, IAggregateRoot
{
    public string Name { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public long StoreId { get; private set; }

    private List<ProductImage> _productImages = [];
    public IReadOnlyCollection<ProductImage> ProductImages => _productImages.AsReadOnly();

    private List<ProductItem> _productItems = [];
    public IReadOnlyCollection<ProductItem> ProductItems => _productItems.AsReadOnly();

    private readonly List<ProductCategory> _productCategories = [];
    public IReadOnlyCollection<ProductCategory> ProductCategories => _productCategories.AsReadOnly();

    public IReadOnlySet<long> CategoryIds => _productCategories.Select(x => x.CategoryId).ToHashSet();

    private Product() { }

    public Product(string name, string description, string userEmail, long appUserId, long storeId)
    {
        Name = Guard.Against.NullOrWhiteSpace(name);
        Description = Guard.Against.NullOrWhiteSpace(description);
        StoreId = Guard.Against.NegativeOrZero(storeId);
        Guard.Against.NullOrWhiteSpace(userEmail);
        Guard.Against.NegativeOrZero(appUserId);
        AddDomainEvent(new ProductAddedEvent(this.Name, userEmail, appUserId, storeId));
    }

    public void Update(string name, string description, string userEmail, long userId)
    {
        Name = Guard.Against.NullOrWhiteSpace(name);
        Description = Guard.Against.NullOrWhiteSpace(description);
        Guard.Against.NullOrWhiteSpace(userEmail);
        Guard.Against.NegativeOrZero(userId);
        AddDomainEvent(new ProductUpdatedEvent(this.Name, userEmail, userId, this.StoreId));
    }

    /// <summary>Soft delete: the row stays so order history keeps working.</summary>
    public void Delete(string userEmail, long userId)
    {
        Guard.Against.NullOrWhiteSpace(userEmail);
        Guard.Against.NegativeOrZero(userId);
        if (IsDeleted)
            return;

        ModifyIsDeleted(true);
        ModifyIsActive(false);
        AddDomainEvent(new ProductDeletedEvent(this.Name, userEmail, userId, this.StoreId));
    }

    /// <summary>
    /// Replaces the product's categories. Removed links are only deleted from the database
    /// when the product was loaded with change tracking.
    /// </summary>
    public void SetCategories(IEnumerable<long> categoryIds)
    {
        var requested = categoryIds.ToHashSet();
        _productCategories.RemoveAll(x => !requested.Contains(x.CategoryId));
        var existing = CategoryIds;
        _productCategories.AddRange(
            requested.Where(id => !existing.Contains(id)).Select(id => new ProductCategory(id))
        );
    }

    public void AddProductImage(ProductImage productImage) => _productImages.Add(productImage);

    public void AddProductItem(ProductItem productItem)
    {
        Guard.Against.Null(productItem);
        EnsureSkuIsUnique(productItem.SKU, except: null);
        EnsureOptionsAreUnique(productItem.InvarientOptionIds, except: null);
        _productItems.Add(productItem);
    }

    public void UpdateProductItem(
        ProductItem productItem,
        string? image,
        string sku,
        int quantity,
        decimal price
    )
    {
        EnsureBelongsToProduct(productItem);
        EnsureSkuIsUnique(sku, except: productItem);
        productItem.UpdateProductItem(image, sku, quantity, price);
    }

    public void ChangeProductItemOptions(ProductItem productItem, IEnumerable<long> invarientOptionIds)
    {
        EnsureBelongsToProduct(productItem);
        var requested = invarientOptionIds.ToHashSet();
        EnsureOptionsAreUnique(requested, except: productItem);
        productItem.SetOptions(requested);
    }

    public void RemoveProductItem(ProductItem productItem)
    {
        EnsureBelongsToProduct(productItem);
        foreach (var image in _productImages.Where(x => x.ProductItemId == productItem.Id))
            image.ClearProductItem();
        _productItems.Remove(productItem);
    }

    private void EnsureBelongsToProduct(ProductItem productItem)
    {
        Guard.Against.Null(productItem);
        if (!_productItems.Contains(productItem))
            throw new DomainException("The product item does not belong to this product.");
    }

    private void EnsureSkuIsUnique(string sku, ProductItem? except)
    {
        var normalizedSku = sku.Trim();
        if (
            _productItems.Any(x =>
                !ReferenceEquals(x, except)
                && string.Equals(x.SKU, normalizedSku, StringComparison.OrdinalIgnoreCase)
            )
        )
            throw new DomainException($"Another variant of this product already uses SKU '{normalizedSku}'.");
    }

    private void EnsureOptionsAreUnique(IReadOnlySet<long> invarientOptionIds, ProductItem? except)
    {
        if (_productItems.Any(x => !ReferenceEquals(x, except) && x.HasSameOptionsAs(invarientOptionIds)))
            throw new DomainException("Another variant of this product already has the same options.");
    }
}
