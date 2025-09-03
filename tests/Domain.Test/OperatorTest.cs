namespace Domain.Test;

[TestClass]
public class OperatorTest
{
    private static readonly string InitialPassword = "password";
    private Operator _operator = new("Test", "Admin", "admin@mail.com", InitialPassword);

    [TestInitialize]
    public void Setup()
    {
        _operator = new("Test", "Admin", "admin@mail.com", InitialPassword);
    }

    [TestMethod]
    public void HasAdminPermissions_ShouldReturnFalse()
    {
        Assert.IsFalse(_operator.HasAdminPermissions);
    }

    [TestMethod]
    public void HasOperatorPermissions_ShouldReturnTrue()
    {
        Assert.IsTrue(_operator.HasOperatorPermissions);
    }

    [TestMethod]
    public void CheckPassword_WhenPasswordIsCorrect_ShouldReturnTrue()
    {
        Assert.IsTrue(_operator.CheckPassword(InitialPassword));
    }
}
