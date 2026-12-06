namespace Ecommerce.Application.Features.CategoryFeature.Commands;

public static class DeleteInvarientCommand
{
    #region Command
    public record Command(Guid CategoryGuid, Guid InvarientGuid) : ICommand<BaseResult<Response>>;
    #endregion

    #region Validator
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator(IReadonlyCategoryRepository readonlyCategoryRepository)
        {
            ClassLevelCascadeMode = CascadeMode.Stop;
            RuleFor(x => x)
                .MustAsync(
                    (command, cancellationToken) =>
                        readonlyCategoryRepository.InvarientExistAsync(
                            command.CategoryGuid,
                            command.InvarientGuid,
                            cancellationToken
                        )
                )
                .WithName(nameof(Command.InvarientGuid))
                .WithMessage("Attribute does not exist in this category");
            // Deleting the attribute cascades to its options, which variants reference with a Restrict FK.
            RuleFor(x => x.InvarientGuid)
                .MustAsync(
                    async (invarientGuid, cancellationToken) =>
                        !await readonlyCategoryRepository.IsInvarientInUseAsync(
                            invarientGuid,
                            cancellationToken
                        )
                )
                .WithMessage("Product variants use options of this attribute");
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
            // Tracked load: EF deletes the attribute (and its options) because it saw them removed.
            var category =
                await categoryRepository.GetByGuidForUpdateAsync(
                    request.CategoryGuid,
                    cancellationToken
                ) ?? throw new DomainException("Category does not exist.");
            category.RemoveInvarient(request.InvarientGuid);
            await categoryRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Response>.Ok(new Response(request.InvarientGuid));
        }
    }
    #endregion

    #region Response
    public record Response(Guid InvarientGuid);
    #endregion
}
