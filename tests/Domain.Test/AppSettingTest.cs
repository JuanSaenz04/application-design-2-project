namespace Domain.Test;

[TestClass]
public class AppSettingTest
{
    private AppSetting _appSetting = null!;

    [TestInitialize]
    public void Setup()
    {
        _appSetting = new AppSetting();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsNotNull(_appSetting);
    }

    [TestMethod]
    public void IdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _appSetting.AppSettingId);
    }

    [TestMethod]
    public void IdSetter_ShouldSetValue()
    {
        var id = Guid.NewGuid();
        _appSetting.AppSettingId = id;
        Assert.AreEqual(id, _appSetting.AppSettingId);
    }

    [TestMethod]
    public void KeyGetter_WhenNotSet_ShouldReturnEmptyString()
    {
        Assert.AreEqual(string.Empty, _appSetting.Key);
    }

    [TestMethod]
    public void KeySetter_ShouldSetValue()
    {
        var key = "TestKey";
        _appSetting.Key = key;
        Assert.AreEqual(key, _appSetting.Key);
    }

    [TestMethod]
    public void ValueGetter_WhenNotSet_ShouldReturnNull()
    {
        Assert.IsNull(_appSetting.Value);
    }

    [TestMethod]
    public void ValueSetter_ShouldSetValue()
    {
        var value = "TestValue";
        _appSetting.Value = value;
        Assert.AreEqual(value, _appSetting.Value);
    }
}
