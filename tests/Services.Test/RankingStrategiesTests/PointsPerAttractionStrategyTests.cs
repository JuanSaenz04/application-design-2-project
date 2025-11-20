using Domain;
using Domain.Enums;
using Services.RankingStrategies;

namespace Services.Test.RankingStrategiesTests;

[TestClass]
public class PointsPerAttractionStrategyTests
{
    private PointsPerAttractionStrategy _strategy = null!;
    private readonly List<User> _testVisitors = Get10Visitors();

    private static List<User> Get10Visitors()
    {
        var visitors = new List<User>();
        for (var i = 0; i < 10; i++)
        {
            var visitor = new User($"Visitor{i + 1}", "Test", $"visitor{i + 1}@test.com", "password", new DateTime(1990, 1, 1))
            {
                UserId = Guid.NewGuid()
            };
            visitors.Add(visitor);
        }

        return visitors;
    }

    private static Visit CreateVisit(User visitor, AttractionType attractionType, DateTime entryTime)
    {
        var attraction = new Attraction
        {
            Name = $"{attractionType} Attraction",
            Type = attractionType
        };

        var ticket = new Ticket
        {
            OwnerId = visitor.UserId
        };

        return new Visit(entryTime, entryTime.AddHours(1), attraction, ticket, visitor);
    }

    [TestInitialize]
    public void Setup()
    {
        _strategy = new PointsPerAttractionStrategy();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<PointsPerAttractionStrategy>(_strategy);
    }

    [TestMethod]
    public void ComputePoints_WhenNoVisits_ShouldReturnEmpty()
    {
        var topVisitors = _strategy.ComputePoints([]);

        Assert.IsNotNull(topVisitors);
        Assert.AreEqual(0, topVisitors.Count);
    }

    [TestMethod]
    public void ComputePoints_WhenOnly5HaveVisits_ShouldReturn5()
    {
        var entryTime = DateTime.Now.AddDays(-10);
        var visits = new List<Visit>();
        for (var i = 0; i < 5; i++)
        {
            var visit = CreateVisit(_testVisitors[i], AttractionType.RollerCoaster, entryTime);
            visits.Add(visit);
        }

        var points = _strategy.ComputePoints(visits);

        Assert.AreEqual(5, points.Count);
        Assert.IsTrue(points.All(p => p.Points == 20));
    }

    [TestMethod]
    public void ComputePoints_WhenDifferentAttractionTypes_ShouldComputeAccordingly()
    {
        var entryTime = DateTime.Now.AddDays(-10);
        var visits = new List<Visit>
        {
            // Visitor 1: 1 RollerCoaster (20 points)
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, entryTime),

            // Visitor 2: 1 Simulator (10 points)
            CreateVisit(_testVisitors[1], AttractionType.Simulator, entryTime),

            // Visitor 3: 1 Show (5 points)
            CreateVisit(_testVisitors[2], AttractionType.Show, entryTime),

            // Visitor 4: 1 InteractiveZone (15 points)
            CreateVisit(_testVisitors[3], AttractionType.InteractiveZone, entryTime),

            // Visitor 5: 2 RollerCoaster (40 points)
            CreateVisit(_testVisitors[4], AttractionType.RollerCoaster, entryTime),
            CreateVisit(_testVisitors[4], AttractionType.RollerCoaster, entryTime.AddHours(2)),

            // Visitor 6: 1 RollerCoaster + 1 Simulator (30 points)
            CreateVisit(_testVisitors[5], AttractionType.RollerCoaster, entryTime),
            CreateVisit(_testVisitors[5], AttractionType.Simulator, entryTime.AddHours(2)),

            // Visitor 7: 3 Shows (15 points)
            CreateVisit(_testVisitors[6], AttractionType.Show, entryTime),
            CreateVisit(_testVisitors[6], AttractionType.Show, entryTime.AddHours(2)),
            CreateVisit(_testVisitors[6], AttractionType.Show, entryTime.AddHours(4)),

            // Visitor 8: 2 Simulators + 1 InteractiveZone (35 points)
            CreateVisit(_testVisitors[7], AttractionType.Simulator, entryTime),
            CreateVisit(_testVisitors[7], AttractionType.Simulator, entryTime.AddHours(2)),
            CreateVisit(_testVisitors[7], AttractionType.InteractiveZone, entryTime.AddHours(4)),

            // Visitor 9: 1 Show + 1 InteractiveZone (20 points)
            CreateVisit(_testVisitors[8], AttractionType.Show, entryTime),
            CreateVisit(_testVisitors[8], AttractionType.InteractiveZone, entryTime.AddHours(2)),

            // Visitor 10: 1 RollerCoaster + 2 InteractiveZone (50 points)
            CreateVisit(_testVisitors[9], AttractionType.RollerCoaster, entryTime),
            CreateVisit(_testVisitors[9], AttractionType.InteractiveZone, entryTime.AddHours(2)),
            CreateVisit(_testVisitors[9], AttractionType.InteractiveZone, entryTime.AddHours(4))
        };

        var transactions = _strategy.ComputePoints(visits);
        var points = transactions
            .GroupBy(t => t.UserId)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Points));

        var expectedPoints = new Dictionary<Guid, int>
        {
            { _testVisitors[9].UserId, 50 }, // Visitor 10
            { _testVisitors[4].UserId, 40 }, // Visitor 5
            { _testVisitors[7].UserId, 35 }, // Visitor 8
            { _testVisitors[5].UserId, 30 }, // Visitor 6
            { _testVisitors[0].UserId, 20 }, // Visitor 1
            { _testVisitors[8].UserId, 20 }, // Visitor 9
            { _testVisitors[3].UserId, 15 }, // Visitor 4
            { _testVisitors[6].UserId, 15 }, // Visitor 7
            { _testVisitors[1].UserId, 10 }, // Visitor 2
            { _testVisitors[2].UserId, 5 },  // Visitor 3
        };

        Assert.IsNotNull(points);
        Assert.AreEqual(10, points.Count);
        Assert.IsTrue(expectedPoints.All(ep => points.ContainsKey(ep.Key) && points[ep.Key] == ep.Value));
    }

    [TestMethod]
    public void ComputePoints_ShouldMarkVisitsAsAccountedForPoints()
    {
        var entryTime = DateTime.Now.AddDays(-10);
        var visits = new List<Visit>
        {
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, entryTime),
            CreateVisit(_testVisitors[1], AttractionType.Simulator, entryTime),
            CreateVisit(_testVisitors[2], AttractionType.Show, entryTime)
        };

        _strategy.ComputePoints(visits);

        Assert.IsTrue(visits.All(v => v.AccountedForPoints == true));
    }

    [TestMethod]
    public void ComputePoints_WhenInvalidAttractionType_ShouldAssignZeroPoints()
    {
        var entryTime = DateTime.Now.AddDays(-10);
        var visitor = _testVisitors[0];

        var attraction = new Attraction
        {
            Name = "Unknown Attraction",
            Type = (AttractionType)999 // Invalid type
        };

        var ticket = new Ticket
        {
            OwnerId = visitor.UserId
        };

        var visit = new Visit(entryTime, entryTime.AddHours(1), attraction, ticket, visitor);

        var visits = new List<Visit> { visit };

        var transactions = _strategy.ComputePoints(visits);

        Assert.AreEqual(1, transactions.Count);
        Assert.IsTrue(transactions.Any(t => t.UserId == visitor.UserId));
        Assert.AreEqual(0, transactions.First(t => t.UserId == visitor.UserId).Points);
    }

    [TestMethod]
    public void ComputePoints_ShouldReturnTransactionsWithProperStrategyName()
    {
        var entryTime = DateTime.Now.AddDays(-10);
        var visits = new List<Visit>
        {
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, entryTime),
            CreateVisit(_testVisitors[1], AttractionType.Simulator, entryTime),
            CreateVisit(_testVisitors[2], AttractionType.Show, entryTime)
        };

        var transactions = _strategy.ComputePoints(visits);

        Assert.IsTrue(transactions.All(t => t.RankingStrategyName == _strategy.Name));
    }
}
