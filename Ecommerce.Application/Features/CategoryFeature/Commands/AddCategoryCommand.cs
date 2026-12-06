namespace Ecommerce.Application.Features.CategoryFeature.Commands;

public class AddCategoryCommand
{
    #region  Command
    public record Command : ICommand<BaseResult<Guid>>
    {
        public string Name { get; set; } = default!;
    }
    #endregion
    #region Validation
    public class AddProductCommandValidation : AbstractValidator<Command>
    {
        public AddProductCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required")
                .MaximumLength(Category.NameMaxLength);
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
            var category = new Category(request.Name, null);
            category = await categoryRepository.AddAsync(category, cancellationToken);
            await categoryRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Guid>.Ok(category.Guid);
        }
    }
    #endregion
}
