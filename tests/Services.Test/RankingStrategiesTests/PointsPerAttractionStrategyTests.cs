using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using Domain;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Mapping;
using Services.RankingStrategies;

namespace Services.Test.RankingStrategiesTests;

[TestClass]
public class PointsPerAttractionStrategyTests
{
    private IMapper _mapper = null!;
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IRepository<Visit> _visitRepository = null!;
    private IRepository<User> _userRepository = null!;
    private PointsPerAttractionStrategy _strategy = null!;
    private readonly List<User> _testVisitors = Get10Visitors();

    private static List<User> Get10Visitors()
    {
        var visitors = new List<User>();
        for(var i = 0; i < 10; i++)
        {
            var visitor = new User($"Visitor{i + 1}", "Test", $"visitor{i + 1}@test.com", "password", new DateTime(1990, 1, 1));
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
            Owner = visitor,
            OwnerId = visitor.UserId
        };

        return new Visit(entryTime, entryTime.AddHours(1), attraction, ticket, visitor);
    }

    [TestInitialize]
    public void Setup()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<UserProfile>(), NullLoggerFactory.Instance);
        _mapper = config.CreateMapper();
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _visitRepository = new VisitRepository(_context);
        _userRepository = new UserRepository(_context);

        foreach(var visitor in _testVisitors)
        {
            _userRepository.Add(visitor);
        }

        _userRepository.Save();

        _strategy = new PointsPerAttractionStrategy(_visitRepository, _mapper);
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
        Assert.IsInstanceOfType<PointsPerAttractionStrategy>(_strategy);
    }

    [TestMethod]
    public void GetTop10RankedVisitors_WhenNoVisits_ShouldReturnEmpty()
    {
        var topVisitors = _strategy.GetTop10RankedVisitors(DateTimeOffset.Now.AddDays(-30));

        Assert.IsNotNull(topVisitors);
        Assert.AreEqual(0, topVisitors.Count());
    }

    [TestMethod]
    public void GetTop10RankedVisitors_WhenOnly5HaveVisits_ShouldReturn5()
    {
        var entryTime = DateTime.Now.AddDays(-10);
        for(var i = 0; i < 5; i++)
        {
            var visit = CreateVisit(_testVisitors[i], AttractionType.RollerCoaster, entryTime);
            _visitRepository.Add(visit);
        }

        _visitRepository.Save();

        var topVisitors = _strategy.GetTop10RankedVisitors(DateTimeOffset.Now.AddDays(-30));

        Assert.IsNotNull(topVisitors);
        Assert.AreEqual(5, topVisitors.Count());
        Assert.IsTrue(_testVisitors.Take(5).All(v => topVisitors.Any(tv => tv.UserId == v.UserId)));
    }

    [TestMethod]
    public void GetTop10RankedVisitors_ShouldReturnCorrectTop10()
    {
        var entryTime = DateTime.Now.AddDays(-10);

        // Visitor 1: 1 RollerCoaster (30 points)
        _visitRepository.Add(CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, entryTime));

        // Visitor 2: 1 Simulator (20 points)
        _visitRepository.Add(CreateVisit(_testVisitors[1], AttractionType.Simulator, entryTime));

        // Visitor 3: 1 Show (10 points)
        _visitRepository.Add(CreateVisit(_testVisitors[2], AttractionType.Show, entryTime));

        // Visitor 4: 1 InteractiveZone (5 points)
        _visitRepository.Add(CreateVisit(_testVisitors[3], AttractionType.InteractiveZone, entryTime));

        // Visitor 5: 2 RollerCoaster (60 points)
        _visitRepository.Add(CreateVisit(_testVisitors[4], AttractionType.RollerCoaster, entryTime));
        _visitRepository.Add(CreateVisit(_testVisitors[4], AttractionType.RollerCoaster, entryTime.AddHours(2)));

        // Visitor 6: 1 RollerCoaster + 1 Simulator (50 points)
        _visitRepository.Add(CreateVisit(_testVisitors[5], AttractionType.RollerCoaster, entryTime));
        _visitRepository.Add(CreateVisit(_testVisitors[5], AttractionType.Simulator, entryTime.AddHours(2)));

        // Visitor 7: 3 Shows (30 points)
        _visitRepository.Add(CreateVisit(_testVisitors[6], AttractionType.Show, entryTime));
        _visitRepository.Add(CreateVisit(_testVisitors[6], AttractionType.Show, entryTime.AddHours(2)));
        _visitRepository.Add(CreateVisit(_testVisitors[6], AttractionType.Show, entryTime.AddHours(4)));

        // Visitor 8: 2 Simulators + 1 InteractiveZone (45 points)
        _visitRepository.Add(CreateVisit(_testVisitors[7], AttractionType.Simulator, entryTime));
        _visitRepository.Add(CreateVisit(_testVisitors[7], AttractionType.Simulator, entryTime.AddHours(2)));
        _visitRepository.Add(CreateVisit(_testVisitors[7], AttractionType.InteractiveZone, entryTime.AddHours(4)));

        // Visitor 9: 1 Show + 1 InteractiveZone (15 points)
        _visitRepository.Add(CreateVisit(_testVisitors[8], AttractionType.Show, entryTime));
        _visitRepository.Add(CreateVisit(_testVisitors[8], AttractionType.InteractiveZone, entryTime.AddHours(2)));

        // Visitor 10: 1 Simulator + 2 InteractiveZone (30 points)
        _visitRepository.Add(CreateVisit(_testVisitors[9], AttractionType.Simulator, entryTime));
        _visitRepository.Add(CreateVisit(_testVisitors[9], AttractionType.InteractiveZone, entryTime.AddHours(2)));
        _visitRepository.Add(CreateVisit(_testVisitors[9], AttractionType.InteractiveZone, entryTime.AddHours(4)));

        _visitRepository.Save();

        var topVisitors = _strategy.GetTop10RankedVisitors(DateTimeOffset.Now.AddDays(-30));

        var expectedOrder = new[]
        {
            _testVisitors[4], // 60 points
            _testVisitors[5], // 50 points
            _testVisitors[7], // 45 points
            _testVisitors[0], // 30 points
            _testVisitors[6], // 30 points
            _testVisitors[9], // 30 points
            _testVisitors[1], // 20 points
            _testVisitors[2], // 10 points
            _testVisitors[8], // 15 points
            _testVisitors[3], // 5 points
        };

        Assert.IsNotNull(topVisitors);
        Assert.AreEqual(10, topVisitors.Count());
        CollectionAssert.AreEqual(expectedOrder.Select(v => v.UserId).ToList(), topVisitors.Select(tv => tv.UserId).ToList());
    }

    [TestMethod]
    public void GetTop10RankedVisitors_WhenVisitsOutsideTimeFrame_ShouldExcludeThem()
    {
        var recentEntryTime = DateTime.Now.AddDays(-5);
        var oldEntryTime = DateTime.Now.AddDays(-40);

        // Recent visits
        _visitRepository.Add(CreateVisit(_testVisitors[0], AttractionType.RollerCoaster, recentEntryTime));
        _visitRepository.Add(CreateVisit(_testVisitors[1], AttractionType.Simulator, recentEntryTime));

        // Old visits
        _visitRepository.Add(CreateVisit(_testVisitors[2], AttractionType.Show, oldEntryTime));
        _visitRepository.Add(CreateVisit(_testVisitors[3], AttractionType.InteractiveZone, oldEntryTime));

        _visitRepository.Save();

        var topVisitors = _strategy.GetTop10RankedVisitors(DateTimeOffset.Now.AddDays(-30));

        Assert.IsNotNull(topVisitors);
        Assert.AreEqual(2, topVisitors.Count());
        Assert.IsTrue(topVisitors.Any(tv => tv.UserId == _testVisitors[0].UserId));
        Assert.IsTrue(topVisitors.Any(tv => tv.UserId == _testVisitors[1].UserId));
        Assert.IsFalse(topVisitors.Any(tv => tv.UserId == _testVisitors[2].UserId));
        Assert.IsFalse(topVisitors.Any(tv => tv.UserId == _testVisitors[3].UserId));
    }
}
