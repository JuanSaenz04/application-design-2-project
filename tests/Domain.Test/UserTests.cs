namespace Domain.Test;

using Domain;
using Domain.Test.Doubles;

[TestClass]
public class UserTests
{
    private TestUser _user = new();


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