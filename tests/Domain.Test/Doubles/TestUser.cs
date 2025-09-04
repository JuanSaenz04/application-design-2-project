using System.Diagnostics.CodeAnalysis;

namespace Domain.Test.Doubles;

internal sealed class TestUser : User
{
    [SetsRequiredMembers]
    public TestUser()
        : base("password")
    {
        FirstName = "Test";
        LastName = "User";
        Email = "test@user.com";
    }
}
