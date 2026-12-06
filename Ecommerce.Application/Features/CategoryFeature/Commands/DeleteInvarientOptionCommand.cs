namespace Ecommerce.Application.Features.CategoryFeature.Commands;

public static class DeleteInvarientOptionCommand
{
    #region Command
    public record Command(Guid CategoryGuid, Guid InvarientGuid, Guid InvarientOptionGuid)
        : ICommand<BaseResult<Response>>;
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
                        readonlyCategoryRepository.InvarientOptionExistAsync(
                            command.CategoryGuid,
                            command.InvarientGuid,
                            command.InvarientOptionGuid,
                            cancellationToken
                        )
                )
                .WithName(nameof(Command.InvarientOptionGuid))
                .WithMessage("Option does not exist in this attribute");
            RuleFor(x => x.InvarientOptionGuid)
                .MustAsync(
                    async (optionGuid, cancellationToken) =>
                        !await readonlyCategoryRepository.IsOptionInUseAsync(
                            optionGuid,
                            cancellationToken
                        )
                )
                .WithMessage("Product variants use this option");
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
            // Tracked load: EF deletes the option because it saw it removed.
            var category =
                await categoryRepository.GetByGuidForUpdateAsync(
                    request.CategoryGuid,
                    cancellationToken
                ) ?? throw new DomainException("Category does not exist.");
            category.RemoveInvarientOption(request.InvarientGuid, request.InvarientOptionGuid);
            await categoryRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Response>.Ok(new Response(request.InvarientOptionGuid));
        }
    }
    #endregion

    #region Response
    public record Response(Guid InvarientOptionGuid);
    #endregion
}
