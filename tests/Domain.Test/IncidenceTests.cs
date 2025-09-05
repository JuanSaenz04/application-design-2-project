namespace Domain.Test;

[TestClass]
public class IncidenceTests
{
    private Incidence _incidence = new Incidence(string.Empty);

    [TestInitialize]
    public void SetUp()
    {
        _incidence = new Incidence(string.Empty);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Incidence>(_incidence);
    }

    [TestMethod]
    public void Reason_Default_ReturnsEmptyString()
    {
        Assert.AreEqual(string.Empty, _incidence.Reason);
    }

    [TestMethod]
    public void Active_Default_IsTrue()
    {
        Assert.AreEqual(true, _incidence.IsActive);
    }

    [TestMethod]
    public void Constructor_WithValidParameters_ShouldSetAllProperties()
    {
        const string reason = "Electrical Fault";
        var attraction = new Incidence(reason);

        Assert.AreEqual(reason, attraction.Reason);
    }

    [TestMethod]
    public void Reason_ChangedToANewReason_ChangesCorrectly()
    {
        _incidence.Reason = "New Reason";
        Assert.AreEqual("New Reason", _incidence.Reason);
    }
}
