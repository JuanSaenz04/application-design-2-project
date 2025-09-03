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
}