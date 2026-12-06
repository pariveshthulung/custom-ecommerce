namespace Ecommerce.Application.Features.CartItemFeature.Commands;

public static class RemoveItemFromCartCommand
{
    #region Command
    public record Command(Guid CartItemGuid, bool Delete) : ICommand<BaseResult<Unit>>;
    #endregion
    #region Validation
    public class CommandValidator : AbstractValidator<Command>
    {
        public CommandValidator(ICartRepository cartRepository)
        {
            RuleFor(x => x.CartItemGuid).NotNull().NotEmpty().WithMessage("Invalid cart item.");

            RuleFor(x => x.CartItemGuid)
                .MustAsync(
                    async (Guid, cancellationToken) =>
                    {
                        var cart = await cartRepository.GetAllAsync(cancellationToken);
                        var cartItem = cart.SelectMany(x => x.CartItems)
                            .FirstOrDefault(x => x.Guid == Guid);
                        return cartItem != null;
                    }
                )
                .WithMessage("Invalid cart item.");
        }
    }
    #endregion
    #region Handler
    public class Handler(ICartRepository cartRepository, ICurrentUserService currentUserService)
        : ICommandHandler<Command, BaseResult<Unit>>
    {
        public async Task<BaseResult<Unit>> Handle(
            Command request,
            CancellationToken cancellationToken
        )
        {
            var cart = await cartRepository.GetByUserIdAsync(
                currentUserService.UserId,
                cancellationToken
            );
            var cartItem = cart
                ?.CartItems.Where(x => x.Guid == request.CartItemGuid)
                .FirstOrDefault();

            if (request.Delete || cartItem!.Quantity == 1)
                cart?.RemoveCartItem(cartItem!);
            else if (cartItem!.Quantity > 0)
                cartItem.SubtractQuantity(1);

            cartRepository.Update(cart!);
            await cartRepository.UnitOfWork.SaveEntitiesAsync(cancellationToken);
            return BaseResult<Unit>.Ok(Unit.Value);
        }
    }
    #endregion
}
