using DTOs.Request.Reward;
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
    public void GetRewards_ShouldReturnEmptyList_WhenNoRewards()
    {
        var rewards = _rewardService.GetRewards();

        Assert.IsNotNull(rewards);
        Assert.AreEqual(0, rewards.Count());
    }

    [TestMethod]
    public void AddReward_ShouldAddReward()
    {
        var _rewardExample = new RewardCreationDTO
        {
            Name = "Example",
            Description = "Example",
            Cost = 100,
            Quantity = 100,
            MembershipLevelRequired = "Premium"
        };

        _rewardService.AddReward(_rewardExample);
        var rewards = _rewardService.GetRewards();

        Assert.AreEqual(1, rewards.Count());
        Assert.IsTrue(rewards.Any(u => u.Name == "Example"));
    }
}
