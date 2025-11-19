using Domain;
using Domain.Enums;
using Services.RankingStrategies;

namespace Services.Test.RankingStrategiesTests;

[TestClass]
public class PointsPerSpecialEventStrategyTests
{
    private PointsPerSpecialEventStrategy _strategy = null!;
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
            Type = attractionType
        };

        Ticket ticket;
        if (isSpecialEvent)
        {
            var @event = new Event();
            @event.AddAttraction(attraction);
            var specialTicket = new SpecialEventTicket
            {
                OwnerId = visitor.UserId,
                VisitDate = entryTime,
                Event = @event
            };
            ticket = specialTicket;
        }
        else
        {
            ticket = new Ticket
            {
                OwnerId = visitor.UserId
            };
        }

        return new Visit(entryTime, entryTime.AddHours(1), attraction, ticket, visitor);
    }

    [TestInitialize]
    public void Setup()
    {
        _strategy = new PointsPerSpecialEventStrategy();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<PointsPerSpecialEventStrategy>(_strategy);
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
            // Visitor 1: 2 visits (one special event) --> 4 points
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, DateTime.Now.AddDays(-1), true),
            CreateVisit(_testVisitors[0], AttractionType.InteractiveZone, DateTime.Now.AddDays(-2)),

            // Visitor 2: 3 visits (no special events) --> 3 points
            CreateVisit(_testVisitors[1], AttractionType.RollerCoaster, DateTime.Now.AddDays(-1)),
            CreateVisit(_testVisitors[1], AttractionType.Show, DateTime.Now.AddDays(-2)),
            CreateVisit(_testVisitors[1], AttractionType.Simulator, DateTime.Now.AddDays(-3)),

            // Visitor 3: 1 visit (special event) --> 3 points
            CreateVisit(_testVisitors[2], AttractionType.InteractiveZone, DateTime.Now.AddDays(-1), true)

            // Visitors 4-10: No visits --> 0 points
        };

        var transactions = _strategy.ComputePoints(visits);
        var topVisitors = transactions
            .GroupBy(t => t.UserId)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Points));

        var expectedPoints = new Dictionary<Guid, int>
        {
            { _testVisitors[0].UserId, 4 },
            { _testVisitors[1].UserId, 3 },
            { _testVisitors[2].UserId, 3 }
        };

        Assert.AreEqual(3, topVisitors.Count);
        Assert.IsTrue(topVisitors.All(tp => expectedPoints.ContainsKey(tp.Key) && expectedPoints[tp.Key] == tp.Value));
    }

    [TestMethod]
    public void ComputePoints_WhenVisitWithSpecialEventTicketToNonIncludedAttraction_ShouldCountAs1Point()
    {
        var visitor = _testVisitors[0];
        var attractionIncluded = new Attraction
        {
            Name = "Included Attraction",
            Type = AttractionType.RollerCoaster
        };
        var attractionNotIncluded = new Attraction
        {
            Name = "Not Included Attraction",
            Type = AttractionType.Show
        };

        var @event = new Event();
        @event.AddAttraction(attractionIncluded);
        var specialTicket = new SpecialEventTicket
        {
            OwnerId = visitor.UserId,
            VisitDate = DateTime.Now.AddDays(-1),
            Event = @event
        };

        var visits = new List<Visit>
        {
            // Visit to included attraction (3 points)
            new Visit(DateTime.Now.AddDays(-1), DateTime.Now.AddDays(-1).AddHours(1), attractionIncluded, specialTicket, visitor),

            // Visit to not included attraction (1 point)
            new Visit(DateTime.Now.AddDays(-2), DateTime.Now.AddDays(-2).AddHours(1), attractionNotIncluded, specialTicket, visitor)
        };

        var transactions = _strategy.ComputePoints(visits);
        var topVisitors = transactions
            .GroupBy(t => t.UserId)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Points));

        Assert.AreEqual(1, topVisitors.Count);
        Assert.IsTrue(topVisitors.ContainsKey(visitor.UserId));
        Assert.AreEqual(4, topVisitors[visitor.UserId]); // 3 + 1 points
    }

    [TestMethod]
    public void ComputePoints_ShouldMarkVisitsAsAccountedForPoints()
    {
        var visits = new List<Visit>
        {
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, DateTime.Now.AddDays(-1), true),
            CreateVisit(_testVisitors[1], AttractionType.Show, DateTime.Now.AddDays(-2))
        };

        _strategy.ComputePoints(visits);

        Assert.IsTrue(visits.All(v => v.AccountedForPoints));
    }

    [TestMethod]
    public void ComputePoints_ShouldReturnTransactionsWithProperStrategyName()
    {
        var visits = new List<Visit>
        {
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, DateTime.Now.AddDays(-1), true),
            CreateVisit(_testVisitors[1], AttractionType.Show, DateTime.Now.AddDays(-2))
        };

        var transactions = _strategy.ComputePoints(visits);

        Assert.IsTrue(transactions.All(t => t.RankingStrategyName == _strategy.Name));
    }
}
