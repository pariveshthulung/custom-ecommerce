namespace Ecommerce.Application.Features.CategoryFeature.Commands;

public static class UpdateInvarientOptionCommand
{
    #region Command
    public record Command : ICommand<BaseResult<Response>>
    {
        public Guid CategoryGuid { get; set; }
        public Guid InvarientGuid { get; set; }
        public Guid InvarientOptionGuid { get; set; }
        public string Value { get; set; } = default!;
    }
    #endregion

    #region Validator
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator(IReadonlyCategoryRepository readonlyCategoryRepository)
        {
            RuleFor(x => x.Value)
                .NotEmpty()
                .WithMessage("Value is required")
                .MaximumLength(InvarientOption.ValueMaxLength);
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
            category.RenameInvarientOption(
                request.InvarientGuid,
                request.InvarientOptionGuid,
                request.Value
            );
            await categoryRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Response>.Ok(new Response(request.InvarientOptionGuid));
        }
    }
    #endregion

    #region Response
    public record Response(Guid InvarientOptionGuid);
    #endregion
}
