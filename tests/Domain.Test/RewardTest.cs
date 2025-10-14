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

    [TestMethod]
    public void Name_Default_ReturnsEmptyString()
    {
        Assert.AreEqual(string.Empty, _reward.Name);
    }

    [TestMethod]
    public void NameSetter_ShouldModifyTheValue()
    {
        const string newNameValue = "New name";
        _reward.Name = newNameValue;
        Assert.AreEqual(newNameValue, _reward.Name);
    }

    [TestMethod]
    public void Description_Default_ReturnsEmptyString()
    {
        Assert.AreEqual(string.Empty, _reward.Description);
    }
}
