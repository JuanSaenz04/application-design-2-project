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
}
