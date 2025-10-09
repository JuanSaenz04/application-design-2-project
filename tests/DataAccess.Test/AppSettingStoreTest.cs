using DataAccess.Helpers;
using DataAccess.Stores;

namespace DataAccess.Test;

[TestClass]
public class AppSettingStoreTest
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private AppSettingStore _appSettingStore = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _appSettingStore = new AppSettingStore(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _factory.Dispose();
        _context.Dispose();
    }

    [TestMethod]
    public void GetValue_WhenNotSet_ReturnsNull()
    {
        var value = _appSettingStore.GetValue("NotSet");
        Assert.IsNull(value);
    }

    [TestMethod]
    public void SetValue_ModifiesValue()
    {
        const string key = "TestKey";
        const string initialValue = "InitialValue";
        _appSettingStore.SetValue(key, initialValue);
        var value = _appSettingStore.GetValue(key);
        Assert.AreEqual(initialValue, value);
    }
}
