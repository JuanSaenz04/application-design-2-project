namespace Services.Test;

[TestClass]
public class RewardServiceTest
{
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        var _rewardService = new RewardService();
        Assert.IsInstanceOfType<RewardService>(_rewardService);
    }

    [TestMethod]
    public void GetEvents_ShouldReturnEmptyList_WhenNoEvents()
    {
        var _rewardService = new RewardService();
        var rewards = _rewardService.GetRewards();

        Assert.IsNotNull(rewards);
        Assert.AreEqual(0, rewards.Count());
    }
}
