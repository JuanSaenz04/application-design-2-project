namespace Domain;

public class Role
{
    public Guid RoleId { get; set; }
    public string Name { get; set; } = string.Empty;

    private Role()
    {
    }

    public Role(string name)
        : this()
    {
        Name = name;
    }
}
