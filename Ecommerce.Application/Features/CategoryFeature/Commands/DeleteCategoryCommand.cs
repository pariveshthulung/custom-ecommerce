namespace Ecommerce.Application.Features.CategoryFeature.Commands;

public static class DeleteCategoryCommand
{
    #region Command
    public record Command(Guid CategoryGuid) : ICommand<BaseResult<Response>>;
    #endregion

    #region Validator
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator(IReadonlyCategoryRepository readonlyCategoryRepository)
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleFor(x => x.CategoryGuid)
                .MustAsync(readonlyCategoryRepository.ExistAsync)
                .WithMessage("Category does not exist");
            RuleFor(x => x.CategoryGuid)
                .MustAsync(
                    async (categoryGuid, cancellationToken) =>
                        !await readonlyCategoryRepository.HasSubCategoriesAsync(
                            categoryGuid,
                            cancellationToken
                        )
                )
                .WithMessage("Delete or move the subcategories first");
            RuleFor(x => x.CategoryGuid)
                .MustAsync(
                    async (categoryGuid, cancellationToken) =>
                        !await readonlyCategoryRepository.HasProductsAsync(
                            categoryGuid,
                            cancellationToken
                        )
                )
                .WithMessage("Products are linked to this category");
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
            category.Delete();
            await categoryRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Response>.Ok(new Response(category.Guid));
        }
    }
    #endregion

    #region Response
    public record Response(Guid CategoryGuid);
    #endregion
}
