using Domain.Enums;

namespace Domain.Test;

[TestClass]
public class VisitorTest
{
    private Visitor _visitor = new("Default", "User", "default@user.com");

    [TestInitialize]
    public void Setup()
    {
        _visitor = new("Default", "User", "default@user.com");
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstanceAndSetProperties()
    {
        Assert.IsInstanceOfType(_visitor, typeof(Visitor));
        Assert.AreEqual("Default", _visitor.FirstName);
        Assert.AreEqual("User", _visitor.LastName);
        Assert.AreEqual("default@user.com", _visitor.Email);
        Assert.AreEqual(MembershipLevel.Standard, _visitor.MembershipLevel);
    }

    [TestMethod]
    public void MembershipLevelGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(MembershipLevel.Standard, _visitor.MembershipLevel);
    }

    [TestMethod]
    public void MembershipLevelSetter_ShouldModifyTheValue()
    {
        _visitor.MembershipLevel = MembershipLevel.Premium;
        Assert.AreEqual(MembershipLevel.Premium, _visitor.MembershipLevel);
    }
}
