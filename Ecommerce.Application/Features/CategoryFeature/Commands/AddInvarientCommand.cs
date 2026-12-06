namespace Ecommerce.Application.Features.CategoryFeature.Commands;

public static class AddInvarientCommand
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
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required")
                .MaximumLength(Invarient.NameMaxLength);
            RuleFor(x => x.CategoryGuid)
                .MustAsync(readonlyCategoryRepository.ExistAsync)
                .WithMessage("Category does not exist");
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
            var invarient = category.AddInvarient(request.Name);
            await categoryRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Response>.Ok(new Response(invarient.Guid));
        }
    }
    #endregion

    #region Response
    public record Response(Guid InvarientGuid);
    #endregion
}
