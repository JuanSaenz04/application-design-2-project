namespace Domain.Test;

using Domain;
using Domain.Test.Doubles;

[TestClass]
public class UserTests
{
    private User _user = new TestUser();


    [TestInitialize]
    public void Setup()
    {
        _user = new TestUser();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<User>(_user);
    }

    [TestMethod]
    public void FirstNameGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual("Test", _user.FirstName);
    }

    [TestMethod]
    public void FirstNameSetter_ShouldModifyTheValue()
    {
        const string newNameValue = "New name";
        _user.FirstName = newNameValue;
        Assert.AreEqual(newNameValue, _user.FirstName);
    }

    [TestMethod]
    public void LastNameGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual("User", _user.LastName);
    }

    [TestMethod]
    public void LastNameSetter_ShouldModifyTheValue()
    {
        const string newNameValue = "New name";
        _user.LastName = newNameValue;
        Assert.AreEqual(newNameValue, _user.LastName);
    }

    [TestMethod]
    public void EmailGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual("test@user.com", _user.Email);
    }

    [TestMethod]
    public void EmailSetter_WhenEmailIsValid_ShouldModifyTheValue()
    {
        const string newEmailValue = "new.email@user.com";
        _user.Email = newEmailValue;
        Assert.AreEqual(newEmailValue, _user.Email);
    }

    [TestMethod]
    public void EmailSetter_WhenEmailIsEmpty_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => _user.Email = "");
    }

    [TestMethod]
    public void EmailSetter_WhenEmailIsMissingAtSign_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => _user.Email = "testuser.com");
    }

    [TestMethod]
    public void EmailSetter_WhenEmailIsMissingDotAfterAtSign_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => _user.Email = "test@usercom");
    }

    [TestMethod]
    public void EmailSetter_WhenEmailStartsWithAtSign_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => _user.Email = "@user.com");
    }

    [TestMethod]
    public void EmailSetter_WhenEmailEndsWithDot_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => _user.Email = "test@user.com.");
    } 
}