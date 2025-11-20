using DataAccess;
using DataAccess.Helpers;
using DataAccess.Interfaces;
using DataAccess.Stores;
using Services.Exceptions;
using Services.Interfaces;
using Services.RankingStrategies;

namespace Services.Test.RankingStrategiesTests;

[TestClass]
public class RankingStrategyProviderTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IAppSettingStore _store = null!;
    private RankingStrategyProvider _provider = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _store = new AppSettingStore(_context);
        var strategies = new List<IRankingStrategy>
        {
            new PointsPerAttractionStrategy(),
            new PointsPerSpecialEventStrategy(),
            new PointsPerComboStrategy()
        };
        var strategyRegistry = new RankingStrategyRegistry(strategies);
        _provider = new(_store, strategyRegistry);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<RankingStrategyProvider>(_provider);
    }

    [TestMethod]
    public void GetActiveStrategy_WhenNotSet_ShouldReturnDefaultValue()
    {
        var strategy = _provider.GetActiveStrategy();

        Assert.IsInstanceOfType<PointsPerAttractionStrategy>(strategy);
    }

    [TestMethod]
    public void SetActiveStrategy_ModifiesActiveStrategy()
    {
        _provider.SetActiveStrategy("PointsPerSpecialEvent");

        var strategy = _provider.GetActiveStrategy();

        Assert.IsInstanceOfType<PointsPerSpecialEventStrategy>(strategy);
    }

    [TestMethod]
    public void SetActiveStrategy_WhenInvalidStrategy_ShouldThrowException()
    {
        Assert.ThrowsException<InvalidStrategyNameException>(() => _provider.SetActiveStrategy("InvalidStrategy"));
    }

    [TestMethod]
    public void GetActiveStrategy_IfInvalidStrategyWasSet_ShouldReturnDefaultStrategy()
    {
        _store.SetValue("ActiveRankingStrategy", "InvalidStrategyName");

        var activeStrategy = _provider.GetActiveStrategy();

        Assert.IsInstanceOfType<PointsPerAttractionStrategy>(activeStrategy);
    }
}
