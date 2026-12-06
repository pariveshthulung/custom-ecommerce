namespace Ecommerce.Domain.AggregatesModel.CategoryAggregate.Entities;

/// <summary>
/// An attribute of a category, e.g. Color or Size. Changed only through <see cref="Category"/>.
/// </summary>
public class Invarient : Entity
{
    public const int NameMaxLength = 255;

    public string Name { get; private set; }
    public long CategoryId { get; private set; }
    private readonly List<InvarientOption> _invarientOptions = [];
    public IReadOnlyCollection<InvarientOption> InvarientOptions => _invarientOptions.AsReadOnly();

    private Invarient(long categoryId, string name)
    {
        CategoryId = Guard.Against.NegativeOrZero(categoryId);
        Name = Guard.Against.NullOrWhiteSpace(name).Trim();
    }

    internal static Invarient Create(long categoryId, string name) => new(categoryId, name);

    internal bool HasName(string name) =>
        string.Equals(Name, name.Trim(), StringComparison.OrdinalIgnoreCase);

    internal void Rename(string name)
    {
        Name = Guard.Against.NullOrWhiteSpace(name).Trim();
    }

    internal InvarientOption AddOption(string value)
    {
        EnsureOptionValueIsUnique(value, except: null);
        var option = InvarientOption.Create(Id, value);
        _invarientOptions.Add(option);
        return option;
    }

    internal void RenameOption(Guid optionGuid, string value)
    {
        var option = GetOption(optionGuid);
        EnsureOptionValueIsUnique(value, except: option);
        option.Rename(value);
    }

    internal void RemoveOption(Guid optionGuid)
    {
        _invarientOptions.Remove(GetOption(optionGuid));
    }

    private InvarientOption GetOption(Guid optionGuid) =>
        _invarientOptions.FirstOrDefault(x => x.Guid == optionGuid)
        ?? throw new DomainException("The option does not belong to this attribute.");

    private void EnsureOptionValueIsUnique(string value, InvarientOption? except)
    {
        Guard.Against.NullOrWhiteSpace(value);
        if (_invarientOptions.Any(x => !ReferenceEquals(x, except) && x.HasValue(value)))
            throw new DomainException(
                $"Attribute '{Name}' already has an option '{value.Trim()}'."
            );
    }
}
