namespace Domain.Test;

[TestClass]
public class MaintenanceTests
{
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        var maintenance = new Maintenance();

        Assert.IsNotNull(maintenance);
    }

    [TestMethod]
    public void Maintenance_ShouldHaveId()
    {
        var expectedId = Guid.NewGuid();

        var maintenance = new Maintenance
        {
            Id = expectedId
        };

        Assert.AreEqual(expectedId, maintenance.Id);
    }

    [TestMethod]
    public void Maintenance_ShouldHaveAttractionNavigationProperty()
    {
        var attraction = new Attraction { Name = "Montaña Rusa" };

        var maintenance = new Maintenance
        {
            Attraction = attraction
        };

        Assert.IsNotNull(maintenance.Attraction);
        Assert.AreEqual(attraction.Name, maintenance.Attraction.Name);
    }

    [TestMethod]
    public void Maintenance_ShouldHaveAttractionId()
    {
        var expectedAttractionId = Guid.NewGuid();

        var maintenance = new Maintenance
        {
            Attraction = new Attraction { AttractionId = expectedAttractionId }
        };

        Assert.AreEqual(expectedAttractionId, maintenance.Attraction?.AttractionId);
    }
}