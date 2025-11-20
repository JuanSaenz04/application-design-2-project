namespace Domain.Test;

[TestClass]
public class PointTransactionTest
{
    private PointTransaction _pointTransaction = null!;
    private static readonly DateTimeOffset DefaultTimestamp = new(2023, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly Guid DefaultGuid = Guid.NewGuid();
    private static readonly Guid DefaultUserGuid = Guid.NewGuid();

    [TestInitialize]
    public void Setup()
    {
        _pointTransaction = new PointTransaction
        {
            PointTransactionId = DefaultGuid,
            UserId = DefaultUserGuid,
            Points = 100,
            Timestamp = DefaultTimestamp,
            Reason = "Test reason"
        };
    }

    [TestMethod]
    public void Constructor_ShouldInitializeInstance()
    {
        Assert.IsInstanceOfType<PointTransaction>(_pointTransaction);
    }

    [TestMethod]
    public void PointTransactionIdGetter_ShouldReturnValueSetOnInitialization()
    {
        Assert.AreEqual(DefaultGuid, _pointTransaction.PointTransactionId);
    }

    [TestMethod]
    public void PointTransactionIdSetter_ShouldUpdateValue()
    {
        var newId = Guid.NewGuid();
        _pointTransaction.PointTransactionId = newId;
        Assert.AreEqual(newId, _pointTransaction.PointTransactionId);
    }

    [TestMethod]
    public void UserIdGetter_ShouldReturnValueSetOnInitialization()
    {
        Assert.AreEqual(DefaultUserGuid, _pointTransaction.UserId);
    }

    [TestMethod]
    public void UserIdSetter_ShouldUpdateValue()
    {
        var newUserId = Guid.NewGuid();
        _pointTransaction.UserId = newUserId;
        Assert.AreEqual(newUserId, _pointTransaction.UserId);
    }

    [TestMethod]
    public void PointsGetter_ShouldReturnValueSetOnInitialization()
    {
        Assert.AreEqual(100, _pointTransaction.Points);
    }

    [TestMethod]
    public void PointsSetter_ShouldUpdateValue()
    {
        _pointTransaction.Points = 200;
        Assert.AreEqual(200, _pointTransaction.Points);
    }

    [TestMethod]
    public void TimestampGetter_ShouldReturnValueSetOnInitialization()
    {
        Assert.AreEqual(DefaultTimestamp, _pointTransaction.Timestamp);
    }

    [TestMethod]
    public void TimestampSetter_ShouldUpdateValue()
    {
        var newTimestamp = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);
        _pointTransaction.Timestamp = newTimestamp;
        Assert.AreEqual(newTimestamp, _pointTransaction.Timestamp);
    }

    [TestMethod]
    public void ReasonGetter_ShouldReturnValueSetOnInitialization()
    {
        Assert.AreEqual("Test reason", _pointTransaction.Reason);
    }

    [TestMethod]
    public void ReasonSetter_ShouldUpdateValue()
    {
        var newReason = "Updated reason";
        _pointTransaction.Reason = newReason;
        Assert.AreEqual(newReason, _pointTransaction.Reason);
    }

    [TestMethod]
    public void RankingStrategyNameGetter_ShouldReturnDefaultEmptyString()
    {
        Assert.AreEqual(string.Empty, _pointTransaction.RankingStrategyName);
    }

    [TestMethod]
    public void RankingStrategyNameSetter_ShouldUpdateValue()
    {
        var newStrategyName = "NewStrategy";
        _pointTransaction.RankingStrategyName = newStrategyName;
        Assert.AreEqual(newStrategyName, _pointTransaction.RankingStrategyName);
    }
}
