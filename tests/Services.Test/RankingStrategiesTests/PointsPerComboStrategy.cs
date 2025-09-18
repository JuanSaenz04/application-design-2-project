using Domain;
using Services.RankingStrategies;

namespace Services.Test.RankingStrategiesTests;

[TestClass]
public class PointsPerComboStrategyTests
{
    private PointsPerComboStrategy _strategy = null!;

    [TestInitialize]
    public void Setup()
    {
        _strategy = new PointsPerComboStrategy();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<PointsPerComboStrategy>(_strategy);
    }

    [TestMethod]
    public void ComputePoints_WhenNoVisits_ShouldReturnEmpty()
    {
        var topVisitors = _strategy.ComputePoints([]);
        Assert.IsNotNull(topVisitors);
        Assert.AreEqual(0, topVisitors.Count);
    }
}
