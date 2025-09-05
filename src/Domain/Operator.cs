using System.Diagnostics.CodeAnalysis;

namespace Domain;

public class Operator : User
{
    public override bool HasOperatorPermissions => true;

    protected Operator()
    {
    }

    [SetsRequiredMembers]
    public Operator(string firstName, string lastName, string email, string initialPassword)
        : base(initialPassword)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }
}
