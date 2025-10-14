using Domain.Enums;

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

    [TestMethod]
    public void DescriptionSetter_ShouldModifyTheValue()
    {
        const string newDescriptionValue = "New name";
        _reward.Description = newDescriptionValue;
        Assert.AreEqual(newDescriptionValue, _reward.Description);
    }

    [TestMethod]
    public void Cost_Default_ReturnsZero()
    {
        Assert.AreEqual(0, _reward.Cost);
    }

    [TestMethod]
    public void CostSetter_ShouldModifyTheValue()
    {
        const int newCostValue = 100;
        _reward.Cost = newCostValue;
        Assert.AreEqual(newCostValue, _reward.Cost);
    }

    [TestMethod]
    public void Quantity_Default_ReturnsZero()
    {
        Assert.AreEqual(0, _reward.Quantity);
    }

    [TestMethod]
    public void QuantitySetter_ShouldModifyTheValue()
    {
        const int newQuantityValue = 100;
        _reward.Quantity = newQuantityValue;
        Assert.AreEqual(newQuantityValue, _reward.Quantity);
    }

    [TestMethod]
    public void MembershipLevelRequiredGetter_WhenNotSet_ShouldReturnNull()
    {
        Assert.IsNull(_reward.MembershipLevelRequired);
    }

    [TestMethod]
    public void MembershipLevelRequiredSetter_ShouldModifyTheValue()
    {
        const MembershipLevel newMembershipLevelRequiredValue = MembershipLevel.Premium;
        _reward.MembershipLevelRequired = newMembershipLevelRequiredValue;
        Assert.AreEqual(newMembershipLevelRequiredValue, _reward.MembershipLevelRequired);
    }

    [TestMethod]
    public void IdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _reward.RewardId);
    }

    [TestMethod]
    public void IdSetter_ShouldModifyTheValue()
    {
        var newId = Guid.NewGuid();
        _reward.RewardId = newId;
        Assert.AreEqual(newId, _reward.RewardId);
    }
}
