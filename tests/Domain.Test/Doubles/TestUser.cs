using System.Diagnostics.CodeAnalysis;

namespace Domain.Test.Doubles;

internal class TestUser : User
{
    [SetsRequiredMembers]
    public TestUser()
    {
        FirstName = "Test";
        LastName = "User";
        Email = "test@user.com";
    }
}