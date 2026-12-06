namespace Ecommerce.Api.Authorization;

/// <summary>
/// Names of the authorization policies used by controllers, e.g. <c>[Authorize(Policy = AuthorizationPolicies.AdminOnly)]</c>.
/// </summary>
public static class AuthorizationPolicies
{
    /// <summary>Catalog and store management: <see cref="Ecommerce.Domain.Enumerations.RoleEnum.AdministrativeRoles"/>.</summary>
    public const string AdminOnly = nameof(AdminOnly);
}
