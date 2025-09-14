using DataAccess.Helpers;
using DataAccess.Stores;

namespace DataAccess.Test;

[TestClass]
public class RankingStrategyStoreTest
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private RankingStrategyStore _rankingStrategyStore = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _rankingStrategyStore = new RankingStrategyStore(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void GetActiveStrategyName_DefaultValue_ReturnsPointsPerVisit()
    {
        var activeStrategy = _rankingStrategyStore.GetActiveStrategyName();
        Assert.AreEqual("PointsPerAttraction", activeStrategy);
    }

    [TestMethod]
    public void SetActiveStrategyName_ChangeToPointsPerSpecialEvent_UpdatesValue()
    {
        _rankingStrategyStore.SetActiveStrategyName("PointsPerSpecialEvent");
        var activeStrategy = _rankingStrategyStore.GetActiveStrategyName();
        Assert.AreEqual("PointsPerSpecialEvent", activeStrategy);
    }
}
