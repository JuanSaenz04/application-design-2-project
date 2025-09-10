using AutoMapper;
using Domain;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Mapping;
using Services.RankingStrategies;

namespace Services.Test.RankingStrategiesTests;

[TestClass]
public class PointsPerAttractionStrategyTests
{
    private IMapper _mapper = null!;
    private PointsPerAttractionStrategy _strategy = null!;
    private readonly List<Visitor> _testVisitors = Get10Visitors();

    private static List<Visitor> Get10Visitors()
    {
        var visitors = new List<Visitor>();
        for(var i = 0; i < 10; i++)
        {
            var visitor = new Visitor($"Visitor{i + 1}", "Test", $"visitor{i + 1}@test.com", "password", new DateTime(1990, 1, 1));
            visitors.Add(visitor);
        }

        return visitors;
    }

    [TestInitialize]
    public void Setup()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<UserProfile>(), NullLoggerFactory.Instance);
        _mapper = config.CreateMapper();

        _strategy = new PointsPerAttractionStrategy(_testVisitors, _mapper);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<PointsPerAttractionStrategy>(_strategy);
    }

    [TestMethod]
    public void GetTop10RankedVisitors_ShouldReturn10Visitors()
    {
        var topVisitors = _strategy.GetTop10RankedVisitors();

        Assert.IsNotNull(topVisitors);
        Assert.AreEqual(10, topVisitors.Count());
        CollectionAssert.AreEquivalent(_testVisitors.Select(v => v.Email).ToList(), topVisitors.Select(v => v.Email).ToList());
    }

    [TestMethod]
    public void GetTop10RankedVisitors_ShouldReturnLessThan10_WhenNotEnoughVisitors()
    {
        var fewVisitors = _testVisitors.Take(5).ToList();
        var strategyWithFewVisitors = new PointsPerAttractionStrategy(fewVisitors, _mapper);

        var topVisitors = strategyWithFewVisitors.GetTop10RankedVisitors();

        Assert.IsNotNull(topVisitors);
        Assert.AreEqual(5, topVisitors.Count());
        CollectionAssert.AreEquivalent(fewVisitors.Select(v => v.Email).ToList(), topVisitors.Select(v => v.Email).ToList());
    }
}
