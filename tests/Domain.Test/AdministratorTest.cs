namespace Domain.Test;

[TestClass]
public class AdministratorTest
{
    private static readonly string InitialPassword = "password";
    private Administrator _administrator = new("Test", "Admin", "admin@mail.com", InitialPassword);

    [TestInitialize]
    public void Setup()
    {
        _administrator = new("Test", "Admin", "admin@mail.com", InitialPassword);
    }

    [TestMethod]
    public void HasAdminPermissions_ShouldReturnTrue()
    {
        Assert.IsTrue(_administrator.HasAdminPermissions);
    }

    [TestMethod]
    public void HasOperatorPermissions_ShouldReturnFalse()
    {
        Assert.IsFalse(_administrator.HasOperatorPermissions);
    }

    [TestMethod]
    public void CheckPassword_WhenPasswordIsCorrect_ShouldReturnTrue()
    {
        Assert.IsTrue(_administrator.CheckPassword(InitialPassword));
    }
}
