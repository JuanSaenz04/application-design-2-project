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
}