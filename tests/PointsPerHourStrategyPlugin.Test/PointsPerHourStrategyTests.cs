using Domain;

namespace PointsPerHourStrategyPlugin.Test;

[TestClass]
public class PointsPerHourStrategyTests
{
    private PointsPerHourStrategy _strategy = null!;

    [TestInitialize]
    public void Setup()
    {
        _strategy = new PointsPerHourStrategy();
    }

    [TestMethod]
    public void Constructor_ShouldInitializeInstance()
    {
        Assert.IsInstanceOfType<PointsPerHourStrategy>(_strategy);
    }

    [TestMethod]
    public void ComputePoints_ShouldReturnExtraPointsDuringSpecifiedHours()
    {
        var user1Id = Guid.NewGuid();
        var user2Id = Guid.NewGuid();

        var user1 = new User("test", "user", "test1@mail.com", "password")
        {
            UserId = user1Id
        };
        var user2 = new User("test", "user", "test2@mail.com", "password")
        {
            UserId = user2Id
        };

        var attraction = new Attraction();
        var ticket1 = new Ticket()
        {
            OwnerId = user1Id
        };
        var ticket2 = new Ticket()
        {
            OwnerId = user2Id
        };

        // Arrange
        var visits = new List<Visit>
        {
            new(new DateTimeOffset(2024, 6, 1, 10, 0, 0, TimeSpan.Zero), null, attraction, ticket1, user1) { UserId = user1Id }, // Within extra points hours
            new(new DateTimeOffset(2024, 6, 1, 23, 0, 0, TimeSpan.Zero), null, attraction, ticket2, user2) { UserId = user2Id }, // Outside extra points hours
            new(new DateTimeOffset(2024, 6, 1, 8, 0, 0, TimeSpan.Zero), null, attraction, ticket2, user2) { UserId = user2Id }, // Outside extra points hours
        };

        // Act
        var result = _strategy.ComputePoints(visits);

        // Assert
        Assert.AreEqual(3, result.Count);

        var firstTransaction = result.First(r => r.UserId == user1Id);
        Assert.AreEqual(5, firstTransaction.Points);
        Assert.AreEqual("Visited during extra points hours (9:00-17:00)", firstTransaction.Reason);

        var user2Transactions = result.Where(r => r.UserId == user2Id);
        Assert.AreEqual(2, user2Transactions.Count());
        Assert.IsTrue(user2Transactions.All(t => t.Points == 1));
        Assert.IsTrue(user2Transactions.All(t => t.Reason == "Visited outside extra points hours"));
    }

    [TestMethod]
    public void Name_ShouldReturnCorrectStrategyName()
    {
        var name = _strategy.Name;

        Assert.AreEqual("PointsPerHour", name);
    }

    [TestMethod]
    public void ComputePoints_ShouldMarkVisitsAsAccountedForPoints()
    {
        var user1Id = Guid.NewGuid();
        var user2Id = Guid.NewGuid();

        var user1 = new User("test", "user", "test1@mail.com", "password")
        {
            UserId = user1Id
        };
        var user2 = new User("test", "user", "test2@mail.com", "password")
        {
            UserId = user2Id
        };

        var attraction = new Attraction();
        var ticket1 = new Ticket()
        {
            OwnerId = user1Id
        };
        var ticket2 = new Ticket()
        {
            OwnerId = user2Id
        };

        var visits = new List<Visit>
        {
            new(new DateTimeOffset(2024, 6, 1, 10, 0, 0, TimeSpan.Zero), null, attraction, ticket1, user1) { UserId = user1Id }, // Within extra points hours
            new(new DateTimeOffset(2024, 6, 1, 23, 0, 0, TimeSpan.Zero), null, attraction, ticket2, user2) { UserId = user2Id }, // Outside extra points hours
            new(new DateTimeOffset(2024, 6, 1, 8, 0, 0, TimeSpan.Zero), null, attraction, ticket2, user2) { UserId = user2Id }, // Outside extra points hours
        };

        _strategy.ComputePoints(visits);

        Assert.IsTrue(visits.All(v => v.AccountedForPoints));
    }
}
