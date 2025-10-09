using Services.Exceptions;
using Services.Interfaces;
using Services.RankingStrategies;

namespace Services.Test.RankingStrategiesTests;

[TestClass]
public class RankingStrategyRegistryTests
{
    private IEnumerable<IRankingStrategy> _strategies = null!;
    private IRankingStrategyRegistry _strategyRegistry = null!;

    [TestInitialize]
    public void Setup()
    {
        _strategies =
        [
            new PointsPerAttractionStrategy(),
            new PointsPerSpecialEventStrategy(),
            new PointsPerComboStrategy()
        ];
        _strategyRegistry = new RankingStrategyRegistry(_strategies);
    }

    [TestMethod]
    public void Constructor_ShouldInitializeRegistry()
    {
        Assert.IsInstanceOfType<RankingStrategyRegistry>(_strategyRegistry);
    }

    [TestMethod]
    public void GetAllStrategyNames_ShouldReturnAllStrategyNames()
    {
        var strategyNames = _strategyRegistry.GetAllStrategyNames().ToList();

        Assert.AreEqual(3, strategyNames.Count);
        CollectionAssert.AreEquivalent(_strategies.Select(s => s.Name).ToList(), strategyNames);
    }

    [TestMethod]
    public void GetStrategy_ValidName_ShouldReturnCorrectStrategy()
    {
        foreach (var strategy in _strategies)
        {
            var retrievedStrategy = _strategyRegistry.GetStrategy(strategy.Name);
            Assert.AreEqual(strategy, retrievedStrategy);
        }
    }

    [TestMethod]
    public void GetStrategy_InvalidName_ShouldThrowException()
    {
        var invalidName = "NonExistentStrategy";
        Assert.ThrowsException<InvalidStrategyNameException>(() => _strategyRegistry.GetStrategy(invalidName));
    }
}
