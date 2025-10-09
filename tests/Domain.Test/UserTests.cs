using Domain.Enums;

namespace Domain.Test;

[TestClass]
public class UserTests
{
    private User _user = null!;

    [TestInitialize]
    public void Setup()
    {
        _user = new("Test", "User", "test@user.com", "password");
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<User>(_user);
    }

    [TestMethod]
    public void IdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _user.UserId);
    }

    [TestMethod]
    public void IdSetter_ShouldModifyTheValue()
    {
        var newId = Guid.NewGuid();
        _user.UserId = newId;
        Assert.AreEqual(newId, _user.UserId);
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
        Assert.ThrowsException<ArgumentException>(() => _user.Email = string.Empty);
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

    [TestMethod]
    public void CheckPassword_WhenPasswordIsCorrect_ShouldReturnTrue()
    {
        Assert.IsTrue(_user.CheckPassword("password"));
    }

    [TestMethod]
    public void CheckPassword_WhenPasswordIsIncorrect_ShouldReturnFalse()
    {
        Assert.IsFalse(_user.CheckPassword("wrongpassword"));
    }

    [TestMethod]
    public void ChangePassword_WhenOldPasswordIsCorrect_ShouldChangeToNewPassword()
    {
        const string newPassword = "newpassword";
        _user.ChangePassword("password", newPassword);
        Assert.IsTrue(_user.CheckPassword(newPassword));
    }

    [TestMethod]
    public void ChangePassword_WhenOldPasswordIsIncorrect_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => _user.ChangePassword("wrongpassword", "newpassword"));
    }

    [TestMethod]
    public void BirthDateGetter_WhenNotSet_ShouldReturnNull()
    {
        Assert.IsNull(_user.BirthDate);
    }

    [TestMethod]
    public void BirthDateSetter_ShouldModifyTheValue()
    {
        var newBirthDate = new DateTimeOffset(new DateTime(1990, 1, 1));
        _user.BirthDate = newBirthDate;
        Assert.AreEqual(newBirthDate, _user.BirthDate);
    }

    [TestMethod]
    public void MembershipLevelGetter_WhenNotSet_ShouldReturnNull()
    {
        Assert.IsNull(_user.MembershipLevel);
    }

    [TestMethod]
    public void MembershipLevelSetter_ShouldModifyTheValue()
    {
        _user.MembershipLevel = MembershipLevel.Premium;
        Assert.AreEqual(MembershipLevel.Premium, _user.MembershipLevel);
    }

    [TestMethod]
    public void GetAge_ShouldReturnCorrectAge()
    {
        var birthDate = DateTimeOffset.Now.AddYears(-25);
        var userWithBirthDate = new User("test", "user", "test@gmail.com", "password", birthDate);
        Assert.AreEqual(25, userWithBirthDate.GetAge());
    }

    [TestMethod]
    public void GetAge_WithNoBirthday_ShouldReturnZero()
    {
        var userWithoutBirthDate = new User("test", "user", "test@gmail.com", "password");
        Assert.AreEqual(0, userWithoutBirthDate.GetAge());
    }

    [TestMethod]
    public void GetAge_WithBirthdayInFutureThisYear_ShouldReturnCorrectAge()
    {
        var birthDate = DateTimeOffset.Now.AddMonths(1);
        var age = DateTimeOffset.Now.Year - birthDate.Year;

        if (DateTimeOffset.Now < birthDate.AddYears(age))
        {
            age--;
        }

        var userWithBirthDate = new User("test", "user", "test@gmail.com", "password", birthDate);
        Assert.AreEqual(age, userWithBirthDate.GetAge());
    }
}
