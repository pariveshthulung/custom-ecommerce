namespace Ecommerce.Domain.Enumerations;

public class RoleEnum(int id, string name) : Enumeration(id, name)
{
    public static RoleEnum Customer = new(1, nameof(Customer));
    public static RoleEnum SuperAdmin = new(2, nameof(SuperAdmin));
    public static RoleEnum Admin = new(3, nameof(Admin));
    public static RoleEnum Sales = new(4, nameof(Sales));

    public static List<RoleEnum> List() => [Customer, SuperAdmin, Admin, Sales];

    public static List<RoleEnum> AdministrativeRoles => [SuperAdmin, Admin];

    // Note: GetAll<RoleEnum>() reflects over public static fields, so do not add non-role static fields.

    /// <summary>
    /// Whether a user with this role may create a user with <paramref name="newUserRole"/>.
    /// Only a SuperAdmin may create administrative accounts (Admin, SuperAdmin); an Admin may create
    /// Sales and Customer accounts; other roles may not create users.
    /// </summary>
    public bool CanAssign(RoleEnum newUserRole)
    {
        if (this == SuperAdmin)
            return true;
        if (this == Admin)
            return newUserRole == Sales || newUserRole == Customer;
        return false;
    }
}
