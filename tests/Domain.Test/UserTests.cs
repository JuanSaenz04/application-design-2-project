namespace Domain.Test;

using Domain;

[TestClass]
public class UserTests
{
    private User _user = new();


    [TestInitialize]
    public void Setup()
    {
        _user = new();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<User>(_user);
    }
}