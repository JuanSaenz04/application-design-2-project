namespace Domain.Test;

[TestClass]
public class RoleTest
{
    private Role _role = null!;

    [TestInitialize]
    public void Setup()
    {
        _role = new Role("TestRole");
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Role>(_role);
    }

    [TestMethod]
    public void IdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _role.RoleId);
    }

    [TestMethod]
    public void IdSetter_ShouldModifyTheValue()
    {
        var newId = Guid.NewGuid();
        _role.RoleId = newId;
        Assert.AreEqual(newId, _role.RoleId);
    }

    [TestMethod]
    public void NameGetter_WhenNotSet_ShouldReturnValueSetInConstructor()
    {
        Assert.AreEqual("TestRole", _role.Name);
    }

    [TestMethod]
    public void NameSetter_ShouldModifyTheValue()
    {
        const string newNameValue = "New role";
        _role.Name = newNameValue;
        Assert.AreEqual(newNameValue, _role.Name);
    }
}
