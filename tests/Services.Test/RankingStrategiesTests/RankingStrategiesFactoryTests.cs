using Services.RankingStrategies;

namespace Services.Test.RankingStrategiesTests;

[TestClass]
public class RankingStrategiesFactoryTests
{
    [TestMethod]
    public void GetStrategy_WhenCalledWithPointsPerAttraction_ShouldReturnPointsPerAttractionStrategy()
    {
        var strategy = RankingStrategiesFactory.GetStrategy("PointsPerAttraction");
        Assert.IsInstanceOfType(strategy, typeof(PointsPerAttractionStrategy));
    }

    [TestMethod]
    public void GetStrategy_WhenCalledWithPointsPerSpecialEvent_ShouldReturnPointsPerSpecialEventStrategy()
    {
        var strategy = RankingStrategiesFactory.GetStrategy("PointsPerSpecialEvent");
        Assert.IsInstanceOfType(strategy, typeof(PointsPerSpecialEventStrategy));
    }

    [TestMethod]
    public void GetStrategy_WhenCalledWithPointsPerCombo_ShouldReturnPointsPerComboStrategy()
    {
        var strategy = RankingStrategiesFactory.GetStrategy("PointsPerCombo");
        Assert.IsInstanceOfType(strategy, typeof(PointsPerComboStrategy));
    }

    [TestMethod]
    public void GetStrategy_WhenCalledWithInvalidName_ShouldThrowArgumentException()
    {
        Assert.ThrowsException<ArgumentException>(() => RankingStrategiesFactory.GetStrategy("InvalidStrategy"));
    }
}
