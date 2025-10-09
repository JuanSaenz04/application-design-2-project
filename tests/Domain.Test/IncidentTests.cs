namespace Domain.Test;

[TestClass]
public class IncidentTests
{
    private Incident _incident = new Incident(string.Empty);

    [TestInitialize]
    public void SetUp()
    {
        _incident = new Incident(string.Empty);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Incident>(_incident);
    }

    [TestMethod]
    public void Reason_Default_ReturnsEmptyString()
    {
        Assert.AreEqual(string.Empty, _incident.Reason);
    }

    [TestMethod]
    public void Active_Default_IsTrue()
    {
        Assert.AreEqual(true, _incident.IsActive);
    }

    [TestMethod]
    public void Constructor_WithValidParameters_ShouldSetAllProperties()
    {
        const string reason = "Electrical Fault";
        var incidence = new Incident(reason);

        Assert.AreEqual(reason, incidence.Reason);
    }

    [TestMethod]
    public void Reason_ChangedToANewReason_ChangesCorrectly()
    {
        _incident.Reason = "New Reason";
        Assert.AreEqual("New Reason", _incident.Reason);
    }
}
