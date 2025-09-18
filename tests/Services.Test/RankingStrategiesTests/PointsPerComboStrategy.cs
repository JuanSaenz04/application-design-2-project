using Domain;
using Services.RankingStrategies;

namespace Services.Test.RankingStrategiesTests;

[TestClass]
public class PointsPerComboStrategyTests
{
    private PointsPerComboStrategy _strategy = null!;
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

    private static Visit CreateVisit(User visitor, AttractionType attractionType, DateTime entryTime, bool isSpecialEvent = false)
    {
        var attraction = new Attraction
        {
            Name = $"{attractionType} Attraction",
            Type = attractionType,
            AttractionId = Guid.NewGuid()
        };

        Ticket ticket;
        if (isSpecialEvent)
        {
            var specialTicket = new SpecialEventTicket
            {
                Owner = visitor,
                OwnerId = visitor.UserId,
                VisitDate = entryTime
            };
            specialTicket.AddAttraction(attraction);
            ticket = specialTicket;
        }
        else
        {
            ticket = new Ticket
            {
                Owner = visitor,
                OwnerId = visitor.UserId
            };
        }

        return new Visit(entryTime, entryTime.AddMinutes(1), attraction, ticket, visitor);
    }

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

    [TestMethod]
    public void ComputePoints_WhenVisits_ShouldComputeAccordingly()
    {
        var visits = new List<Visit>
        {
            // Visitor 1: 2 visits in combo window--> 5 points
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, DateTime.Today, true),
            CreateVisit(_testVisitors[0], AttractionType.InteractiveZone, DateTime.Today.AddMinutes(1)),
            CreateVisit(_testVisitors[0], AttractionType.InteractiveZone, DateTime.Today.AddHours(1)),

            // Visitor 2: 3 visits in combo window--> 10 points
            CreateVisit(_testVisitors[1], AttractionType.RollerCoaster, DateTime.Today),
            CreateVisit(_testVisitors[1], AttractionType.Show, DateTime.Today.AddMinutes(1)),
            CreateVisit(_testVisitors[1], AttractionType.Simulator, DateTime.Today.AddMinutes(21)),
            CreateVisit(_testVisitors[1], AttractionType.Simulator, DateTime.Today.AddMinutes(20)),

            // Visitor 3: 1 visit --> 0 points
            CreateVisit(_testVisitors[2], AttractionType.InteractiveZone, DateTime.Now.AddDays(-1), true)

            // Visitors 4-10: No visits --> 0 points
        };

        var topVisitors = _strategy.ComputePoints(visits);

        var expectedPoints = new Dictionary<Guid, int>
        {
            { _testVisitors[0].UserId, 5 },
            { _testVisitors[1].UserId, 10 },
            { _testVisitors[2].UserId, 0 }
        };

        Assert.AreEqual(3, topVisitors.Count);
        Assert.IsTrue(topVisitors.All(tp => expectedPoints.ContainsKey(tp.Key) && expectedPoints[tp.Key] == tp.Value));
    }
}
