namespace Domain.Test;

[TestClass]
public class IncidenceTests
{
    private Incidence _incidence = new Incidence();

    [TestInitialize]
    public void SetUp()
    {
        _incidence = new Incidence();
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
    public void Active_Default_IsFalse()
    {
        Assert.AreEqual(false, _incidence.IsActive);
    }
}