namespace Ecommerce.Application.Features.CategoryFeature.Commands;

public static class AddInvarientOptionCommand
{
    #region Command
    public record Command : ICommand<BaseResult<Response>>
    {
        public Guid CategoryGuid { get; set; }
        public Guid InvarientGuid { get; set; }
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
                        readonlyCategoryRepository.InvarientExistAsync(
                            command.CategoryGuid,
                            command.InvarientGuid,
                            cancellationToken
                        )
                )
                .WithName(nameof(Command.InvarientGuid))
                .WithMessage("Attribute does not exist in this category");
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
            var option = category.AddInvarientOption(request.InvarientGuid, request.Value);
            await categoryRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Response>.Ok(new Response(option.Guid));
        }
    }
    #endregion

    #region Response
    public record Response(Guid InvarientOptionGuid);
    #endregion
}
