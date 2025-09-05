using System.Diagnostics.CodeAnalysis;

namespace Domain;

public class Administrator : User
{
    public override bool HasAdminPermissions => true;

    protected Administrator()
    {
    }

    [SetsRequiredMembers]
    public Administrator(string firstName, string lastName, string email, string initialPassword)
        : base(initialPassword)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }
}
