namespace Ecommerce.Application.Features.ProductItemFeature.Commands;

public static class UpdateProductItemCommand
{
    #region Command
    public record Command : ICommand<BaseResult<Response>>
    {
        public Guid ProductGuid { get; set; }
        public Guid ProductItemGuid { get; set; }
        public string? Image { get; set; }
        public string SKU { get; set; } = default!;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
    #endregion

    #region Validator
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator(IReadonlyProductRepository readonlyProductRepository)
        {
            RuleFor(x => x.SKU).NotEmpty().WithMessage("Sku is required");
            RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0).WithMessage("Invalid quantity");
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Invalid price");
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

    #region  Handler
    public class CommandHandler(IProductRepository productRepository)
        : ICommandHandler<Command, BaseResult<Response>>
    {
        public async Task<BaseResult<Response>> Handle(
            Command request,
            CancellationToken cancellationToken
        )
        {
            var product = await productRepository.GetByGuidAsync(
                request.ProductGuid,
                cancellationToken
            );
            var productItem = product!.ProductItems.First(x => x.Guid == request.ProductItemGuid);
            product.UpdateProductItem(
                productItem,
                request.Image,
                request.SKU,
                request.Quantity,
                request.Price
            );
            productRepository.Update(product);
            await productRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Response>.Ok(new Response(productItem.Guid));
        }
    }
    #endregion

    #region Response
    public record Response(Guid ProductItemGuid);
    #endregion
}
