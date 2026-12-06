namespace Ecommerce.Application.Features.ProductItemFeature.Commands;

public static class DeleteProductItemCommand
{
    #region Command
    public record Command(Guid ProductGuid, Guid ProductItemGuid) : ICommand<BaseResult<Unit>>;
    #endregion

    #region Validator
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator(IReadonlyProductRepository readonlyProductRepository)
        {
            RuleFor(x => x)
                .MustAsync(
                    (command, cancellationToken) =>
                        readonlyProductRepository.ExistAsync(
                            command.ProductGuid,
                            command.ProductItemGuid,
                            cancellationToken
                        )
                )
                .WithName(nameof(Command.ProductItemGuid))
                .WithMessage("Product item does not exist");
        }
    }
    #endregion

    #region Handler
    public class CommandHandler(IProductRepository productRepository)
        : ICommandHandler<Command, BaseResult<Unit>>
    {
        public async Task<BaseResult<Unit>> Handle(
            Command request,
            CancellationToken cancellationToken
        )
        {
            // Tracked load: removing a child from a detached aggregate does not delete it.
            var product = await productRepository.GetByGuidForUpdateAsync(
                request.ProductGuid,
                cancellationToken
            );
            var productItem = product!.ProductItems.First(x => x.Guid == request.ProductItemGuid);
            product.RemoveProductItem(productItem);
            await productRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Unit>.Ok(Unit.Value);
        }
    }
    #endregion
}
