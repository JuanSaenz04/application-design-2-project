using Services.Interfaces;

namespace Services.Test;

[TestClass]
public class RewardServiceTest
{
    private IRewardService _rewardService = null!;

    [TestInitialize]
    public void Setup()
    {
        _rewardService = new RewardService();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<RewardService>(_rewardService);
    }

    [TestMethod]
    public void GetEvents_ShouldReturnEmptyList_WhenNoEvents()
    {
        var rewards = _rewardService.GetRewards();

        Assert.IsNotNull(rewards);
        Assert.AreEqual(0, rewards.Count());
    }
}
