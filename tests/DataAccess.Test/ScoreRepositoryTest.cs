using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;

namespace DataAccess.Test;

[TestClass]
public class ScoreRepositoryTest
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private ScoreRepository _repository = null!;
    private UserRepository _userRepository = null!;

    private User GetTestUser()
    {
        var user = new User("Test", "User", "test@mail.com", "password", DateTimeOffset.Now.AddYears(-20));

        _userRepository.Add(user);
        _userRepository.Save();

        return user;
    }

    [TestInitialize]
    public void Initialize()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new ScoreRepository(_context);
        _userRepository = new UserRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void GetById_WhenScoreDoesNotExist_ShouldReturnNull()
    {
        var score = _repository.GetById(Guid.NewGuid());
        Assert.IsNull(score);
    }

    [TestMethod]
    public void Add_ShouldAddScore()
    {
        var user = GetTestUser();

        var score = new Score
        {
            UserId = user.UserId,
        };

        _repository.Add(score);
        _repository.Save();

        var retrievedScore = _repository.GetById(score.ScoreId);

        Assert.IsNotNull(retrievedScore);
        Assert.AreEqual(user.UserId, retrievedScore.UserId);
    }

    [TestMethod]
    public void Add_ShouldSetId()
    {
        var user = GetTestUser();

        var score = new Score
        {
            UserId = user.UserId,
        };

        _repository.Add(score);
        _repository.Save();

        Assert.AreNotEqual(Guid.Empty, score.ScoreId);
    }

    [TestMethod]
    public void Delete_ShouldRemoveScore()
    {
        var user = GetTestUser();

        var score = new Score
        {
            UserId = user.UserId,
        };

        _repository.Add(score);
        _repository.Save();

        _repository.Delete(score.ScoreId);
        _repository.Save();

        var retrievedScore = _repository.GetById(score.ScoreId);

        Assert.IsNull(retrievedScore);
    }

    [TestMethod]
    public void Update_ShouldModifyScore()
    {
        var user = GetTestUser();

        var score = new Score
        {
            UserId = user.UserId,
            AccumulatedPoints = 3
        };

        _repository.Add(score);
        _repository.Save();

        score.AccumulatedPoints = 5;
        _repository.Update(score);
        _repository.Save();

        var retrievedScore = _repository.GetById(score.ScoreId);

        Assert.IsNotNull(retrievedScore);
        Assert.AreEqual(5, retrievedScore.AccumulatedPoints);
    }

    [TestMethod]
    public void GetAll_ShouldReturnAllScores()
    {
        var user = GetTestUser();

        var score1 = new Score
        {
            UserId = user.UserId,
        };

        var score2 = new Score
        {
            UserId = user.UserId,
        };

        _repository.Add(score1);
        _repository.Add(score2);
        _repository.Save();

        var scores = _repository.GetAll();

        Assert.AreEqual(2, scores.Count());
    }

    [TestMethod]
    public void GetAll_WithPredicate_ShouldReturnFilteredScores()
    {
        var user = GetTestUser();

        var score1 = new Score
        {
            UserId = user.UserId,
            AccumulatedPoints = 3
        };

        var score2 = new Score
        {
            UserId = user.UserId,
            AccumulatedPoints = 5
        };

        _repository.Add(score1);
        _repository.Add(score2);
        _repository.Save();

        var scores = _repository.GetAll(s => s.AccumulatedPoints > 3);

        Assert.AreEqual(1, scores.Count());
        Assert.IsTrue(scores.All(s => s.AccumulatedPoints > 3));
    }
}
