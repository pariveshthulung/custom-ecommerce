namespace Ecommerce.Domain.AggregatesModel.ProductAggregate.Entities;

/// <summary>
/// Maps a <see cref="ProductItem"/> (variant) to one <c>InvarientOption</c> that defines it,
/// e.g. the "Red / M" T-shirt has two ProductConfirms: Color=Red and Size=M.
/// </summary>
public class ProductConfirm : Entity
{
    public long ProductItemId { get; private set; }
    public long InvarientOptionId { get; private set; }

    private ProductConfirm() { }

    internal ProductConfirm(long invarientOptionId)
    {
        InvarientOptionId = Guard.Against.NegativeOrZero(invarientOptionId);
    }
}
