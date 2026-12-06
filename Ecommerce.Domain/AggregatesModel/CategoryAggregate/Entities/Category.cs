namespace Ecommerce.Domain.AggregatesModel.CategoryAggregate.Entities;

/// <summary>
/// Aggregate root for a node of the category tree and its attributes (<see cref="Invarient"/>)
/// with their options (<see cref="InvarientOption"/>). Attributes and options are changed only
/// through this class so their uniqueness rules are always enforced.
/// </summary>
public class Category : Entity, IAggregateRoot
{
    public const int NameMaxLength = 255;

    public string Name { get; private set; } = default!;

    public long? ParentCategoryId { get; private set; }
    public Category? ParentCategory { get; private set; }

    private readonly List<Category> _subCategories = [];
    public IReadOnlyCollection<Category> SubCategories => _subCategories.AsReadOnly();

    private readonly List<Invarient> _invarients = [];
    public IReadOnlyCollection<Invarient> Invarients => _invarients.AsReadOnly();

    public Category(string name, long? parentCategoryId = null)
    {
        Name = Guard.Against.NullOrWhiteSpace(name).Trim();
        ParentCategoryId = parentCategoryId;
    }

    public static Category Create(string name, long? parentCategoryId = null)
    {
        return new Category(name, parentCategoryId);
    }

    /// <summary>
    /// Adds a child category. Names are unique among siblings (case ignored); the caller must have
    /// loaded <see cref="SubCategories"/> (ICategoryRepository.GetByGuidForUpdateAsync does).
    /// </summary>
    public Category AddSubCategory(string name)
    {
        Guard.Against.NullOrWhiteSpace(name);
        if (_subCategories.Any(x => x.HasName(name)))
            throw new DomainException($"Category '{Name}' already has a subcategory named '{name.Trim()}'.");
        var subCategory = new Category(name, Id);
        _subCategories.Add(subCategory);
        return subCategory;
    }

    public bool HasName(string name) =>
        string.Equals(Name, name.Trim(), StringComparison.OrdinalIgnoreCase);

    public void Update(string name)
    {
        Name = Guard.Against.NullOrWhiteSpace(name).Trim();
    }

    /// <summary>
    /// Soft delete. The caller checks first that no products or subcategories use the category.
    /// </summary>
    public void Delete()
    {
        IsDeleted = true;
        IsActive = false;
    }

    public Invarient AddInvarient(string name)
    {
        EnsureInvarientNameIsUnique(name, except: null);
        var invarient = Invarient.Create(Id, name);
        _invarients.Add(invarient);
        return invarient;
    }

    public void RenameInvarient(Guid invarientGuid, string name)
    {
        var invarient = GetInvarient(invarientGuid);
        EnsureInvarientNameIsUnique(name, except: invarient);
        invarient.Rename(name);
    }

    public void RemoveInvarient(Guid invarientGuid)
    {
        _invarients.Remove(GetInvarient(invarientGuid));
    }

    public InvarientOption AddInvarientOption(Guid invarientGuid, string value) =>
        GetInvarient(invarientGuid).AddOption(value);

    public void RenameInvarientOption(Guid invarientGuid, Guid optionGuid, string value) =>
        GetInvarient(invarientGuid).RenameOption(optionGuid, value);

    public void RemoveInvarientOption(Guid invarientGuid, Guid optionGuid) =>
        GetInvarient(invarientGuid).RemoveOption(optionGuid);

    private Invarient GetInvarient(Guid invarientGuid) =>
        _invarients.FirstOrDefault(x => x.Guid == invarientGuid)
        ?? throw new DomainException("The attribute does not belong to this category.");

    private void EnsureInvarientNameIsUnique(string name, Invarient? except)
    {
        Guard.Against.NullOrWhiteSpace(name);
        if (_invarients.Any(x => !ReferenceEquals(x, except) && x.HasName(name)))
            throw new DomainException(
                $"Category '{Name}' already has an attribute named '{name.Trim()}'."
            );
    }
}
