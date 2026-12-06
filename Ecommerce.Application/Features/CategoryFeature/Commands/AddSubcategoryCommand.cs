namespace Ecommerce.Application.Features.CategoryFeature.Commands;

public class AddSubcategoryCommand
{
    #region  Command
    public record Command : ICommand<BaseResult<Guid>>
    {
        public Guid CategoryGuid { get; set; }
        public List<SubCategoryModel> SubCategories { get; set; } = [];
    }

    public record SubCategoryModel(string Name);
    #endregion

    #region Validation
    public class AddProductCommandValidation : AbstractValidator<Command>
    {
        public AddProductCommandValidation(IReadonlyCategoryRepository readonlyCategoryRepository)
        {
            RuleFor(x => x.SubCategories).NotEmpty().WithMessage("Add at least one subcategory");
            RuleForEach(x => x.SubCategories)
                .ChildRules(subCategory =>
                    subCategory
                        .RuleFor(x => x.Name)
                        .NotEmpty()
                        .WithMessage("Name is required")
                        .MaximumLength(Category.NameMaxLength)
                );
            RuleFor(x => x.CategoryGuid)
                .MustAsync(readonlyCategoryRepository.ExistAsync)
                .WithMessage("Category does not exist");
        }
    }
    #endregion
    #region  Handler
    public class Handler(ICategoryRepository categoryRepository)
        : ICommandHandler<Command, BaseResult<Guid>>
    {
        public async Task<BaseResult<Guid>> Handle(
            Command request,
            CancellationToken cancellationToken
        )
        {
            // Tracked: only the new subcategories are inserted; the parent row is left as it is.
            var category =
                await categoryRepository.GetByGuidForUpdateAsync(
                    request.CategoryGuid,
                    cancellationToken
                ) ?? throw new DomainException("Category does not exist.");
            foreach (var subCategory in request.SubCategories)
                category.AddSubCategory(subCategory.Name);
            await categoryRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Guid>.Ok(category.Guid);
        }
    }
    #endregion
}
