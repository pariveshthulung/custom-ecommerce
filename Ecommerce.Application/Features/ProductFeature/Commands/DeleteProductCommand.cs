namespace Ecommerce.Application.Features.ProductFeature.Commands;

public static class DeleteProductCommand
{
    #region Command
    public record Command(Guid ProductGuid) : ICommand<BaseResult<Unit>>;
    #endregion

    #region Validation
    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator(IReadonlyProductRepository readonlyProductRepository)
        {
            RuleFor(x => x.ProductGuid).NotEmpty().WithMessage("Product id is required");
            RuleFor(x => x.ProductGuid)
                .MustAsync(readonlyProductRepository.ExistAsync)
                .WithMessage("Product doesnot exist");
        }
    }
    #endregion

    #region Handler
    /// <summary>Soft delete: the product is hidden but kept for order history.</summary>
    public class Handler(IProductRepository productRepository, ICurrentUserService currentUserService)
        : ICommandHandler<Command, BaseResult<Unit>>
    {
        public async Task<BaseResult<Unit>> Handle(
            Command request,
            CancellationToken cancellationToken
        )
        {
            var product = await productRepository.GetByGuidAsync(
                request.ProductGuid,
                cancellationToken
            );
            product!.Delete(currentUserService.UserEmail, currentUserService.UserId);
            productRepository.Update(product);
            await productRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Unit>.Ok(Unit.Value);
        }
    }
    #endregion
}
