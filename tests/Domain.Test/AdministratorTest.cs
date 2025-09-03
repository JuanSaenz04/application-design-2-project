namespace Domain.Test;

[TestClass]
public class AdministratorTest
{
    private Administrator _administrator = new("Test", "Admin", "admin@mail.com");

    [TestInitialize]
    public void Setup()
    {
        _administrator = new("Test", "Admin", "admin@mail.com");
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
}
