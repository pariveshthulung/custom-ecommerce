namespace Ecommerce.Shared.Model;

public record CurrentUser
{
    public static CurrentUser Empty => new();

    private CurrentUser() { }

    public CurrentUser(long id, Guid guid, string name, string email, Role role)
    {
        Id = id;
        Guid = guid;
        Name = name;
        Email = email;
        Role = role;
    }

    public long Id { get; set; }
    public Guid Guid { get; set; }
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
    public Role Role { get; set; } = default!;
}
