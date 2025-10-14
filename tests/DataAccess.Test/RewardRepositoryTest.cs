using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;

[TestClass]
public class RewardRepositoryTest
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private RewardRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new RewardRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void Add_ShouldPersistReward()
    {
        var newReward = new Reward("Reward1");

        _repository.Add(newReward);
        _repository.Save();

        var retrievedReward = _repository.GetAll(r => r.Name == "Reward1").FirstOrDefault();
        Assert.IsNotNull(retrievedReward);
        Assert.AreEqual("Reward1", retrievedReward.Name);
    }

    [TestMethod]
    public void GetAll_WhenNoRewards_ShouldReturnEmpty()
    {
        var rewards = _repository.GetAll();

        Assert.IsNotNull(rewards);
        Assert.IsFalse(rewards.Any());
    }

    [TestMethod]
    public void GetAll_WithMultipleRewards_ShouldReturnAll()
    {
        _repository.Add(new Reward("Reward1"));
        _repository.Add(new Reward("Reward2"));
        _repository.Save();

        var rewards = _repository.GetAll();

        Assert.AreEqual(2, rewards.Count());
    }

    [TestMethod]
    public void GetAll_WithPredicate_ShouldReturnFilteredRewards()
    {
        _repository.Add(new Reward("Reward1"));
        _repository.Add(new Reward("Reward2"));
        _repository.Add(new Reward("Reward3"));
        _repository.Save();

        var Reward1s = _repository.GetAll(r => r.Name == "Reward1");

        Assert.AreEqual(1, Reward1s.Count());
        Assert.AreEqual("Reward1", Reward1s.First().Name);
    }

    [TestMethod]
    public void GetById_WithExistingReward_ShouldReturnReward()
    {
        var rewardToAdd = new Reward("Reward1");
        _repository.Add(rewardToAdd);
        _repository.Save();
        var addedReward = _repository.GetAll(r => r.Name == "Reward1").First();

        var foundReward = _repository.GetById(addedReward.RewardId);

        Assert.IsNotNull(foundReward);
        Assert.AreEqual(addedReward.RewardId, foundReward.RewardId);
    }

    [TestMethod]
    public void GetById_WithNonExistentReward_ShouldReturnNull()
    {
        var nonExistentId = Guid.NewGuid();

        var foundReward = _repository.GetById(nonExistentId);

        Assert.IsNull(foundReward);
    }

    [TestMethod]
    public void Update_ShouldModifyExistingReward()
    {
        var originalReward = new Reward("OldName");
        _repository.Add(originalReward);
        _repository.Save();
        var rewardToUpdate = _repository.GetAll(r => r.Name == "OldName").First();

        rewardToUpdate.Name = "NewName";
        _repository.Update(rewardToUpdate);
        _repository.Save();

        var rewardFromDb = _repository.GetById(rewardToUpdate.RewardId);
        Assert.IsNotNull(rewardFromDb);
        Assert.AreEqual("NewName", rewardFromDb.Name);
    }

    [TestMethod]
    public void Delete_WithExistingReward_ShouldRemoveReward()
    {
        var rewardToDelete = new Reward("Temporary");
        _repository.Add(rewardToDelete);
        _repository.Save();
        var addedReward = _repository.GetAll(r => r.Name == "Temporary").First();

        _repository.Delete(addedReward.RewardId);
        _repository.Save();

        var rewardFromDb = _repository.GetById(addedReward.RewardId);
        Assert.IsNull(rewardFromDb);
    }
}
