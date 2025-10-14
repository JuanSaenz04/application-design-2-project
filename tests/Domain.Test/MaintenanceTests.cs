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
}