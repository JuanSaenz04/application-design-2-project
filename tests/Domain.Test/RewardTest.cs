namespace Domain.Test;

[TestClass]
public class RewardTest
{
    private Reward _reward = new();

    [TestInitialize]
    public void Setup()
    {
        _reward = new();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Reward>(_reward);
    }
}
