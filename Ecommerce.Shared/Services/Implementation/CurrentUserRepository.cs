namespace Ecommerce.Shared.Services.Implementation;

public class CurrentUserRepository(
    IHttpContextAccessor httpContextAccessor,
    ILogger<CurrentUserRepository> logger
) : ICurrentUserRepository
{
    public async Task<CurrentUser> GetCurrentUserAsync()
    {
        var user = CurrentUser.Empty;

        try
        {
            if (httpContextAccessor.HttpContext is null)
                return CurrentUser.Empty;

            var name = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value;
            var role = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value;
            var email = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value;
            long.TryParse(
                httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out var userId
            );
            int.TryParse(
                httpContextAccessor.HttpContext?.User?.FindFirst("RoleId")?.Value,
                out var roleId
            );
            Guid.TryParse(
                httpContextAccessor.HttpContext?.User.FindFirst("UserGuid")?.Value,
                out var userGuid
            );

            return await Task.FromResult(
                new CurrentUser(userId, userGuid, name, email, new Role(roleId, role))
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }

    public Role GetUserRoleAsync()
    {
        try
        {
            var role = httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Role)?.Value;
            int.TryParse(
                httpContextAccessor.HttpContext?.User?.FindFirst("RoleId")?.Value,
                out var roleId
            );
            return new Role(roleId, role);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            throw;
        }
    }
}
