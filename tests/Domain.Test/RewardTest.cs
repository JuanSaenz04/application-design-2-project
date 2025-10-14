namespace Domain.Test;

[TestClass]
public class RewardTest
{
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        var _reward = new Reward();
        Assert.IsInstanceOfType<Event>(_reward);
    }
}
