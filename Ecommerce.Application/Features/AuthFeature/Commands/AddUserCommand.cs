namespace Ecommerce.Application.Features.AuthFeature.Commands;

public class AddUserCommand
{
    #region Command
    public record Command : ICommand<BaseResult<Response>>
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNo { get; set; } = default!;
        public string Password { get; set; } = default!;
        public int RoleId { get; set; }
    }
    #endregion

    #region Validation
    public class RegisterCommandValidator : AbstractValidator<Command>
    {
        public RegisterCommandValidator(
            IAppUserReadonlyRepository appUserReadonlyRepository,
            ICurrentUserService currentUserService
        )
        {
            RuleFor(x => x.RoleId)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Role is required")
                .Must(roleId => FindRole(roleId) is not null)
                .WithMessage("Role does not exist")
                // Fail closed: an unknown or missing caller role cannot assign anything.
                .Must(roleId =>
                    FindRole(currentUserService.UserRole)?.CanAssign(FindRole(roleId)!) ?? false
                )
                .WithMessage("You don't have permission to create a user with this role.");
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("Invalid first name.");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("Invalid last name.");
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required.")
                .Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")
                .WithMessage("Invalid email format.");
            RuleFor(x => x.Email)
                .MustAsync(
                    async (email, cancellationToken) =>
                    {
                        var currentUser = await currentUserService.GetCurrentUserAsync();
                        return !await appUserReadonlyRepository.ExistAsync(
                            email,
                            currentUser.StoreId.GetValueOrDefault(),
                            cancellationToken
                        );
                    }
                )
                .WithMessage("Email already exist.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password is required");
            RuleFor(x => x.PhoneNo)
                .NotEmpty()
                .WithMessage("Phone number is required.")
                .Matches(@"^\+?[1-9]\d{1,14}$")
                .WithMessage("Invalid phone number format.");
        }

        // Lookups that return null instead of throwing, so bad input is a 400 and not a 500.
        private static RoleEnum? FindRole(int roleId) =>
            Enumeration.GetAll<RoleEnum>().FirstOrDefault(role => role.Id == roleId);

        private static RoleEnum? FindRole(string? roleName) =>
            Enumeration.GetAll<RoleEnum>().FirstOrDefault(role => role.Name == roleName);
    }
    #endregion

    #region  Handler
    public class RegisterCommandHandler(
        ILogger<RegisterCommandHandler> logger,
        UserManager<AppUser> userManager,
        ICurrentUserService currentUserService
    ) : ICommandHandler<Command, BaseResult<Response>>
    {
        public async Task<BaseResult<Response>> Handle(
            Command request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var currentUser = await currentUserService.GetCurrentUserAsync();
                var appUser = new AppUser(
                    request.FirstName,
                    request.LastName,
                    request.Email,
                    request.PhoneNo,
                    request.RoleId,
                    currentUser.Id,
                    currentUser.StoreId
                );

                var validationResult = await userManager.CreateAsync(appUser, request.Password);

                if (!validationResult.Succeeded)
                {
                    var errors = validationResult
                        .Errors.Select(e => new Error(400, e.Code, e.Description))
                        .ToList();
                    return BaseResult<Response>.Failure(errors);
                }

                return BaseResult<Response>.Ok(new Response(appUser.UserGuid));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error registering user");
                throw;
            }
        }
    }
    #endregion

    #region Response
    public record Response(Guid UserGuid);
    #endregion
}
