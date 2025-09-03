namespace Domain.Test;

[TestClass]
public class OperatorTest
{
    private Operator _operator = new("Test", "Admin", "admin@mail.com");

    [TestInitialize]
    public void Setup()
    {
        _operator = new("Test", "Admin", "admin@mail.com");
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
}
