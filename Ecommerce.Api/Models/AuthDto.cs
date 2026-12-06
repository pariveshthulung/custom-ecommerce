namespace Ecommerce.Api.Models;

public record LoginDto() : IMapTo<LoginCommand.Command>
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
}

public record RegisterDto : UserBaseDto, IMapTo<RegisterCommand.Command> { }

public record AddUserDto : UserBaseDto
{
    public int RoleId { get; set; }
}

public record UserBaseDto
{
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string PhoneNo { get; set; } = default!;
    public string Password { get; set; } = default!;
}

public static class AuthExtension
{
    public static AddUserCommand.Command ToCommand(this AddUserDto dto)
    {
        return new AddUserCommand.Command
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Password = dto.Password,
            PhoneNo = dto.PhoneNo,
            RoleId = dto.RoleId,
        };
    }
}
