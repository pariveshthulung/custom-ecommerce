namespace Ecommerce.Shared.Services;

public interface ICurrentUserRepository
{
    Task<CurrentUser> GetCurrentUserAsync();
    Role GetUserRoleAsync();
}
