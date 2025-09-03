namespace Domain.Test;

[TestClass]
public class IncidenceTests
{
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        var incidence = new Incidence();

        Assert.IsInstanceOfType<Incidence>(incidence);
    }
}