using System.Diagnostics.CodeAnalysis;

namespace Domain;

public class Administrator : User
{
    public override bool HasAdminPermissions => true;

    [SetsRequiredMembers]
    public Administrator(string firstName, string lastName, string email)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }
}
