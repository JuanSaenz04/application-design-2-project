namespace Domain.Test;

[TestClass]
public class ScoreTest
{
    private Score _score = null!;

    [TestInitialize]
    public void Setup()
    {
        _score = new Score();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Score>(_score);
    }

    [TestMethod]
    public void IdGetter_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _score.ScoreId);
    }

    [TestMethod]
    public void IdSetter_ShouldSetValue()
    {
        var id = Guid.NewGuid();
        _score.ScoreId = id;
        Assert.AreEqual(id, _score.ScoreId);
    }

    [TestMethod]
    public void UserIdGetter_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _score.UserId);
    }

    [TestMethod]
    public void UserIdSetter_ShouldSetValue()
    {
        var userId = Guid.NewGuid();
        _score.UserId = userId;
        Assert.AreEqual(userId, _score.UserId);
    }

    [TestMethod]
    public void LastUpdatedGetter_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(default, _score.LastUpdated);
    }

    [TestMethod]
    public void LastUpdatedSetter_ShouldSetValue()
    {
        var lastUpdated = DateTimeOffset.Now;
        _score.LastUpdated = lastUpdated;
        Assert.AreEqual(lastUpdated, _score.LastUpdated);
    }

    [TestMethod]
    public void AccumulatedPointsGetter_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(0, _score.AccumulatedPoints);
    }

    [TestMethod]
    public void AccumulatedPointsSetter_ShouldSetValue()
    {
        var points = 100;
        _score.AccumulatedPoints = points;
        Assert.AreEqual(points, _score.AccumulatedPoints);
    }

    [TestMethod]
    public void DateGetter_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(default, _score.Date);
    }

    [TestMethod]
    public void DateSetter_ShouldSetValue()
    {
        var date = DateOnly.FromDateTime(DateTime.Now);
        _score.Date = date;
        Assert.AreEqual(date, _score.Date);
    }
}
