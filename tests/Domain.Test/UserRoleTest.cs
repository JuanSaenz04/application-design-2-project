namespace Domain.Test;

[TestClass]
public class UserRoleTest
{
    private UserRole _userRole = null!;

    [TestInitialize]
    public void Setup()
    {
        _userRole = new();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<UserRole>(_userRole);
    }

    [TestMethod]
    public void UserIdGetter_ShouldReturnDefaultValues()
    {
        Assert.AreEqual(Guid.Empty, _userRole.UserId);
    }

    [TestMethod]
    public void UserIdSetter_ShouldModifyTheValue()
    {
        var newUserId = Guid.NewGuid();
        _userRole.UserId = newUserId;
        Assert.AreEqual(newUserId, _userRole.UserId);
    }

    [TestMethod]
    public void RoleIdGetter_ShouldReturnDefaultValues()
    {
        Assert.AreEqual(Guid.Empty, _userRole.RoleId);
    }

    [TestMethod]
    public void RoleIdSetter_ShouldModifyTheValue()
    {
        var newRoleId = Guid.NewGuid();
        _userRole.RoleId = newRoleId;
        Assert.AreEqual(newRoleId, _userRole.RoleId);
    }

    [TestMethod]
    public void UserSetter_ShouldSetTheUser()
    {
        var user = new User("Test", "User", "user@mail.com", "password");
        _userRole.User = user;
        Assert.AreEqual(user, _userRole.User);
    }

    [TestMethod]
    public void RoleSetter_ShouldSetTheRole()
    {
        var role = new Role("Visitor");
        _userRole.Role = role;
        Assert.AreEqual(role, _userRole.Role);
    }
}
