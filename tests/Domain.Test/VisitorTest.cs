using Domain.Enums;

namespace Domain.Test;

[TestClass]
public class VisitorTest
{
    private static readonly DateTime _defaultBirthDate = new(1990, 1, 1);
    private static readonly string InitialPassword = "password";
    private Visitor _visitor = new("Default", "User", "default@user.com", InitialPassword, _defaultBirthDate);

    [TestInitialize]
    public void Setup()
    {
        _visitor = new("Default", "User", "default@user.com", InitialPassword, _defaultBirthDate);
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

    [TestMethod]
    public void BirthDateGetter_WhenSetInConstructor_ShouldReturnSetValue()
    {
        Assert.AreEqual(_defaultBirthDate, _visitor.BirthDate);
    }

    [TestMethod]
    public void BirthDateSetter_ShouldModifyTheValue()
    {
        var newBirthDate = new DateTime(2002, 2, 2);
        _visitor.BirthDate = newBirthDate;
        Assert.AreEqual(newBirthDate, _visitor.BirthDate);
    }

    [TestMethod]
    public void CheckPassword_WhenPasswordIsCorrect_ShouldReturnTrue()
    {
        Assert.IsTrue(_visitor.CheckPassword(InitialPassword));
    }
}
