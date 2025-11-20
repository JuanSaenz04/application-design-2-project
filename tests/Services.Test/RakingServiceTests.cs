using DataAccess;
using DataAccess.Helpers;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using DataAccess.Stores;
using Domain;
using Domain.Enums;
using Services.Interfaces;
using Services.RankingStrategies;

namespace Services.Test;

[TestClass]
public class RankingServiceTests
{
    private TestDbContextFactory _dbContextFactory = null!;
    private SqlContext _context = null!;
    private IRepository<Visit> _visitRepository = null!;
    private IRepository<User> _userRepository = null!;
    private IRepository<Score> _scoreRepository = null!;
    private IRepository<PointTransaction> _transactionRepository = null!;
    private IAppSettingStore _appSettingStore = null!;
    private ITimeService _timeService = null!;
    private IRankingStrategyProvider _strategyProvider = null!;
    private RankingService _rankingService = null!;

    private void Add10Users()
    {
        for (var i = 1; i <= 10; i++)
        {
            var user = new User("Test" + i, "User" + i, $"test{i}@mail.com", "password");
            _userRepository.Add(user);
        }

        _userRepository.Save();
    }

    [TestInitialize]
    public void Setup()
    {
        _dbContextFactory = new TestDbContextFactory();
        _context = _dbContextFactory.CreateDbContext();
        _visitRepository = new VisitRepository(_context);
        _userRepository = new UserRepository(_context);
        _scoreRepository = new ScoreRepository(_context);
        _transactionRepository = new PointTransactionRepository(_context);
        _appSettingStore = new AppSettingStore(_context);

        _timeService = new TimeService(_appSettingStore);
        _timeService.SetCurrentTime(new DateTimeOffset(2023, 1, 1, 12, 0, 0, TimeSpan.Zero));
        var strategies = new List<IRankingStrategy>
        {
            new PointsPerAttractionStrategy(),
            new PointsPerSpecialEventStrategy(),
            new PointsPerComboStrategy()
        };
        var strategyRegistry = new RankingStrategyRegistry(strategies);
        _strategyProvider = new RankingStrategyProvider(_appSettingStore, strategyRegistry);

        _rankingService = new RankingService(
            _scoreRepository,
            _visitRepository,
            _userRepository,
            _transactionRepository,
            _timeService,
            _strategyProvider);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _dbContextFactory.Dispose();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<RankingService>(_rankingService);
    }

    [TestMethod]
    public void GetTop10RankedVisitors_ShouldReturnEmptyList_WhenNoVisits()
    {
        var topVisitors = _rankingService.GetTop10RankedVisitors();
        Assert.IsNotNull(topVisitors);
        Assert.AreEqual(0, topVisitors.Count());
    }

    [TestMethod]
    public void GetTop10RankedVisitors_ShouldReturn10Users_When10UsersWithVisits()
    {
        Add10Users();
        var users = _userRepository.GetAll();

        var now = _timeService.CurrentTime;
        foreach (var user in users)
        {
            var ticket = new Ticket() { OwnerId = user.UserId, VisitDate = now };
            var visit = new Visit(now.AddMinutes(-30), now, new Attraction() { Type = AttractionType.RollerCoaster }, ticket, user);
            _visitRepository.Add(visit);
        }

        _visitRepository.Save();

        var topVisitors = _rankingService.GetTop10RankedVisitors();
        Assert.IsNotNull(topVisitors);
        Assert.AreEqual(10, topVisitors.Count());
    }

    [TestMethod]
    public void GetTop10RankedVisitors_WhenScoresExist_ShouldUpdateScores()
    {
        Add10Users();
        var users = _userRepository.GetAll().ToList();

        var now = _timeService.CurrentTime;
        foreach (var user in users)
        {
            var ticket = new Ticket() { OwnerId = user.UserId, VisitDate = now };
            var visit = new Visit(now.AddMinutes(-30), now, new Attraction() { Type = AttractionType.RollerCoaster }, ticket, user);
            _visitRepository.Add(visit);
        }

        // Each user has one visit worth 20 points
        _visitRepository.Save();

        // First call to populate scores
        _rankingService.GetTop10RankedVisitors();

        _timeService.SetCurrentTime(_timeService.CurrentTime.AddHours(1));
        now = _timeService.CurrentTime;

        // Add more visits to update scores
        foreach (var user in users)
        {
            var ticket = new Ticket() { OwnerId = user.UserId, VisitDate = now };
            var visit = new Visit(now.AddMinutes(-30), now, new Attraction() { Type = AttractionType.InteractiveZone }, ticket, user);
            _visitRepository.Add(visit);
        }

        // Each user has another visit worth 15 points (total 35 points)
        _visitRepository.Save();

        // Second call to update scores
        var topVisitors2 = _rankingService.GetTop10RankedVisitors();

        Assert.IsNotNull(topVisitors2);
        Assert.AreEqual(10, topVisitors2.Count());
        Assert.IsTrue(topVisitors2.All(u => u.TotalScore == 35));
    }

    [TestMethod]
    public void SetRankingStrategy_ShouldUpdatePointsWithOldStrategy()
    {
        Add10Users();
        var users = _userRepository.GetAll().ToList();

        var now = _timeService.CurrentTime;
        foreach (var user in users)
        {
            var ticket = new Ticket() { OwnerId = user.UserId, VisitDate = now };
            var visit = new Visit(now.AddMinutes(-30), now, new Attraction() { Type = AttractionType.RollerCoaster }, ticket, user);
            _visitRepository.Add(visit);
        }

        // Each user has one visit worth 20 points
        _visitRepository.Save();

        // First call to populate scores with initial strategy
        var topVisitors1 = _rankingService.GetTop10RankedVisitors();

        Assert.IsNotNull(topVisitors1);
        Assert.AreEqual(10, topVisitors1.Count());
        Assert.IsTrue(topVisitors1.All(u => u.TotalScore == 20));

        // Change strategy to PointsPerVisitStrategy
        _strategyProvider.SetActiveStrategy("PointsPerSpecialEvent");

        _timeService.SetCurrentTime(_timeService.CurrentTime.AddHours(1));
        now = _timeService.CurrentTime;

        // Add more visits to update scores with new strategy
        foreach (var user in users)
        {
            var ticket = new Ticket() { OwnerId = user.UserId, VisitDate = now };
            var visit = new Visit(now.AddMinutes(-30), now, new Attraction() { Type = AttractionType.InteractiveZone }, ticket, user);
            _visitRepository.Add(visit);
        }

        // Each user has another visit worth 1 point with the new strategy (total 21 points)
        _visitRepository.Save();

        // Second call to update scores with new strategy
        var topVisitors2 = _rankingService.GetTop10RankedVisitors();

        Assert.IsNotNull(topVisitors2);
        Assert.AreEqual(10, topVisitors2.Count());
        Assert.IsTrue(topVisitors2.All(u => u.TotalScore == 21));
    }

    [TestMethod]
    public void SetRankingStrategy_WhenVisits_ShouldComputePointsWithOldStrategy()
    {
        Add10Users();
        var users = _userRepository.GetAll().ToList();

        var now = _timeService.CurrentTime;
        foreach (var user in users)
        {
            var ticket = new Ticket() { OwnerId = user.UserId, VisitDate = now };
            var visit = new Visit(now.AddMinutes(-30), now, new Attraction() { Type = AttractionType.RollerCoaster }, ticket, user);
            _visitRepository.Add(visit);
        }

        // Each user has one visit worth 20 points
        _visitRepository.Save();

        _rankingService.SetRankingStrategy("PointsPerSpecialEvent");

        _timeService.SetCurrentTime(_timeService.CurrentTime.AddHours(1));
        now = _timeService.CurrentTime;

        // Add more visits to update scores with new strategy
        foreach (var user in users)
        {
            var ticket = new Ticket() { OwnerId = user.UserId, VisitDate = now };
            var visit = new Visit(now.AddMinutes(-30), now, new Attraction() { Type = AttractionType.InteractiveZone }, ticket, user);
            _visitRepository.Add(visit);
        }

        // Each user has another visit worth 1 point with the new strategy (total 21 points)
        _visitRepository.Save();

        // Second call to update scores with new strategy
        var topVisitors2 = _rankingService.GetTop10RankedVisitors();

        Assert.IsNotNull(topVisitors2);
        Assert.AreEqual(10, topVisitors2.Count());
        Assert.IsTrue(topVisitors2.All(u => u.TotalScore == 21));
    }

    [TestMethod]
    public void SetRankingStrategy_WhenVisitsNotAccountedForPoints_ShouldSetVisitsAsAccounted()
    {
        Add10Users();
        var users = _userRepository.GetAll().ToList();
        _rankingService.SetRankingStrategy("PointsPerCombo");

        var now = _timeService.CurrentTime;
        var user = users.First();
        var ticket = new Ticket() { OwnerId = user.UserId, VisitDate = now };
        var visit = new Visit(now.AddMinutes(-30), now, new Attraction() { Type = AttractionType.RollerCoaster }, ticket, user);
        var visit2 = new Visit(now.AddMinutes(-25), now, new Attraction() { Type = AttractionType.Simulator }, ticket, user);
        var visit3 = new Visit(now.AddMinutes(-1), now, new Attraction() { Type = AttractionType.Simulator }, ticket, user);
        _visitRepository.Add(visit);
        _visitRepository.Add(visit2);
        _visitRepository.Add(visit3);

        // The first user has two visits worth 5 points (combo) and one not in combo
        _visitRepository.Save();

        _rankingService.SetRankingStrategy("PointsPerSpecialEvent");

        Assert.IsTrue(_visitRepository.GetAll().All(v => v.AccountedForPoints));
    }

    [TestMethod]
    public void UpdateUserRankings_ShouldAddNewTransactions()
    {
        Add10Users();
        var users = _userRepository.GetAll().ToList();

        var now = _timeService.CurrentTime;
        foreach (var user in users)
        {
            var ticket = new Ticket() { OwnerId = user.UserId, VisitDate = now };
            var visit = new Visit(now.AddMinutes(-30), now, new Attraction() { Type = AttractionType.RollerCoaster }, ticket, user);
            _visitRepository.Add(visit);
        }

        // Each user has one visit worth 20 points
        _visitRepository.Save();

        // First call to populate scores
        _rankingService.GetTop10RankedVisitors();

        var transactions = _transactionRepository.GetAll().ToList();
        Assert.AreEqual(10, transactions.Count);
        Assert.IsTrue(transactions.All(t => t.Points == 20));
    }

    [TestMethod]
    public void UpdateUserRanking_ShouldAddNewTransactionsWithTimeServiceTime()
    {
        Add10Users();
        var users = _userRepository.GetAll().ToList();

        var now = _timeService.CurrentTime;
        foreach (var user in users)
        {
            var ticket = new Ticket() { OwnerId = user.UserId, VisitDate = now };
            var visit = new Visit(now.AddMinutes(-30), now, new Attraction() { Type = AttractionType.RollerCoaster }, ticket, user);
            _visitRepository.Add(visit);
        }

        // Each user has one visit worth 20 points
        _visitRepository.Save();

        // First call to populate scores
        _rankingService.GetTop10RankedVisitors();

        var transactions = _transactionRepository.GetAll().ToList();
        Assert.AreEqual(10, transactions.Count);
        Assert.IsTrue(transactions.All(t => t.Timestamp == now));
    }

    [TestMethod]
    public void SetRankingStrategy_IfInvalidStrategyWasSet_ShouldNotThrow()
    {
        _appSettingStore.SetValue("ActiveRankingStrategy", "InvalidStrategyName");

        _rankingService.SetRankingStrategy("PointsPerAttraction");
    }
}
