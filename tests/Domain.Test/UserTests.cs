namespace Domain.Test;

using Domain;

[TestClass]
public class UserTests
{
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        var user = new User();

        Assert.IsInstanceOfType<User>(user);
    }
}