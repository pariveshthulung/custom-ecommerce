namespace Ecommerce.Domain.AggregatesModel.CategoryAggregate.Entities;

/// <summary>
/// A value of an attribute, e.g. Red for Color. Changed only through <see cref="Category"/>.
/// </summary>
public class InvarientOption : Entity
{
    public const int ValueMaxLength = 255;

    public long InvarientId { get; private set; }
    public string Value { get; private set; } = default!;

    private InvarientOption(long invarientId, string value)
    {
        InvarientId = Guard.Against.NegativeOrZero(invarientId);
        Value = Guard.Against.NullOrWhiteSpace(value).Trim();
    }

    internal static InvarientOption Create(long invarientId, string value) => new(invarientId, value);

    internal bool HasValue(string value) =>
        string.Equals(Value, value.Trim(), StringComparison.OrdinalIgnoreCase);

    internal void Rename(string value)
    {
        Value = Guard.Against.NullOrWhiteSpace(value).Trim();
    }
}
