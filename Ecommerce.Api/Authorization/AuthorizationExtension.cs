using Ecommerce.Domain.Enumerations;

namespace Ecommerce.Api.Authorization;

public static class AuthorizationExtension
{
    public static IServiceCollection AddEcommerceAuthorization(this IServiceCollection services)
    {
        // Role names must match the ClaimTypes.Role value TokenService writes (RoleEnum.Name).
        var administrativeRoleNames = RoleEnum.AdministrativeRoles.Select(role => role.Name).ToArray();

        services
            .AddAuthorizationBuilder()
            .AddPolicy(
                AuthorizationPolicies.AdminOnly,
                policy => policy.RequireAuthenticatedUser().RequireRole(administrativeRoleNames)
            );

        return services;
    }
}
