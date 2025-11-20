using Domain;
using Domain.Enums;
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

    private static Visit CreateVisit(User visitor, AttractionType attractionType, DateTimeOffset entryTime, bool isSpecialEvent = false)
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

        ticket.TicketId = Guid.NewGuid();

        return new Visit(entryTime, entryTime.AddMinutes(1), attraction, ticket, visitor)
        {
            VisitId = Guid.NewGuid()
        };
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
        var now = DateTimeOffset.Now;

        var visits = new List<Visit>
        {
            // Visitor 1: 2 visits in combo window --> 5 points
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, now, true),
            CreateVisit(_testVisitors[0], AttractionType.InteractiveZone, now.AddMinutes(1)),
            CreateVisit(_testVisitors[0], AttractionType.InteractiveZone, now.AddHours(1)),

            // Visitor 2: 3 visits in combo window --> 10 points
            CreateVisit(_testVisitors[1], AttractionType.RollerCoaster, now),
            CreateVisit(_testVisitors[1], AttractionType.Show, now.AddMinutes(1)),
            CreateVisit(_testVisitors[1], AttractionType.Simulator, now.AddMinutes(21)),
            CreateVisit(_testVisitors[1], AttractionType.Simulator, now.AddMinutes(20)),

            // Visitor 3: 1 visit --> 0 points
            CreateVisit(_testVisitors[2], AttractionType.InteractiveZone, DateTime.Now.AddDays(-1), true)

            // Visitors 4-10: No visits --> 0 points
        };

        var transactions = _strategy.ComputePoints(visits);
        var topVisitors = transactions
            .GroupBy(t => t.UserId)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Points));

        var expectedPoints = new Dictionary<Guid, int>
        {
            { _testVisitors[0].UserId, 5 },
            { _testVisitors[1].UserId, 10 },
            { _testVisitors[2].UserId, 0 }
        };

        Assert.AreEqual(2, topVisitors.Count);
        Assert.IsTrue(topVisitors.All(tp => expectedPoints.ContainsKey(tp.Key) && expectedPoints[tp.Key] == tp.Value));
    }

    [TestMethod]
    public void ComputePoints_ShouldMarkVisitsAsAccountedForPoints()
    {
        var now = DateTimeOffset.Now;

        var visits = new List<Visit>
        {
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, now, true),
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, now.AddMinutes(-40), true),
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, now.AddMinutes(-35), true),
            CreateVisit(_testVisitors[0], AttractionType.InteractiveZone, now.AddDays(-2)),
        };

        _strategy.ComputePoints(visits);

        // Visit 0 should not be marked as accounted for points since it can still form a combo with future visits
        Assert.IsFalse(visits[0].AccountedForPoints);

        // Visit 1 and 2 should be marked as accounted for points since they are part of a combo
        Assert.IsTrue(visits[1].AccountedForPoints);

        // Visit 3 should be marked as accounted for points since it can't form any combo
        Assert.IsTrue(visits[2].AccountedForPoints);
    }

    [TestMethod]
    public void ComputePoints_ShouldReturnTransactionsWithProperStrategyName()
    {
        var now = DateTimeOffset.Now;

        var visits = new List<Visit>
        {
            // Visitor 1: 2 visits in combo window --> 5 points
            CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, now, true),
            CreateVisit(_testVisitors[0], AttractionType.InteractiveZone, now.AddMinutes(1)),
            CreateVisit(_testVisitors[0], AttractionType.InteractiveZone, now.AddHours(1)),
        };

        var transactions = _strategy.ComputePoints(visits);

        Assert.IsTrue(transactions.All(t => t.RankingStrategyName == _strategy.Name));
    }
}
