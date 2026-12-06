namespace Ecommerce.Application.Features.CategoryFeature.Commands;

public static class UpdateCategoryCommand
{
    #region Command
    public record Command : ICommand<BaseResult<Response>>
    {
        public Guid CategoryGuid { get; set; }
        public string Name { get; set; } = default!;
    }
    #endregion

    #region Validator
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator(IReadonlyCategoryRepository readonlyCategoryRepository)
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required")
                .MaximumLength(Category.NameMaxLength);
            RuleFor(x => x.CategoryGuid)
                .MustAsync(readonlyCategoryRepository.ExistAsync)
                .WithMessage("Category does not exist");
            RuleFor(x => x)
                .MustAsync(
                    async (command, cancellationToken) =>
                        !await readonlyCategoryRepository.IsSiblingNameTakenAsync(
                            command.CategoryGuid,
                            command.Name,
                            cancellationToken
                        )
                )
                .WithName(nameof(Command.Name))
                .WithMessage("Another category at this level already has this name");
        }
    }
    #endregion

    #region Handler
    public class Handler(ICategoryRepository categoryRepository)
        : ICommandHandler<Command, BaseResult<Response>>
    {
        public async Task<BaseResult<Response>> Handle(
            Command request,
            CancellationToken cancellationToken
        )
        {
            var category =
                await categoryRepository.GetByGuidForUpdateAsync(
                    request.CategoryGuid,
                    cancellationToken
                ) ?? throw new DomainException("Category does not exist.");
            category.Update(request.Name);
            await categoryRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Response>.Ok(new Response(category.Guid));
        }
    }
    #endregion

    #region Response
    public record Response(Guid CategoryGuid);
    #endregion
}
