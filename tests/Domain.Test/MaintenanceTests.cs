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
            AttractionId = expectedAttractionId
        };

        Assert.AreEqual(expectedAttractionId, maintenance.AttractionId);
    }

    [TestMethod]
    public void Maintenance_ShouldHaveDescription()
    {
        var expectedDescription = "Revision de metales";

        var maintenance = new Maintenance
        {
            Description = expectedDescription
        };
        Assert.AreEqual(expectedDescription, maintenance.Description);
    }

    [TestMethod]
    public void Description_ShouldNotBeNull_ByDefault()
    {
        var maintenance = new Maintenance();

        Assert.IsNotNull(maintenance.Description);
        Assert.AreEqual(string.Empty, maintenance.Description);
    }

    [TestMethod]
    public void Maintenance_ShouldHaveScheduledStartDateTime()
    {
        var expectedDate = DateTimeOffset.Now.AddDays(7);

        var maintenance = new Maintenance
        {
            ScheduledStart = expectedDate
        };

        Assert.AreEqual(expectedDate, maintenance.ScheduledStart);
    }

    [TestMethod]
    public void Maintenance_ShouldHaveEstimatedDuration()
    {
        var expectedDuration = TimeSpan.FromHours(3);

        var maintenance = new Maintenance
        {
            EstimatedDuration = expectedDuration
        };

        Assert.AreEqual(expectedDuration, maintenance.EstimatedDuration);
    }

    [TestMethod]
    public void Maintenance_IncidentId_ShouldBeNullable()
    {
        var maintenance = new Maintenance();

        Assert.IsNull(maintenance.IncidentId);
    }

    [TestMethod]
    public void Maintenance_CanSetGeneratedIncidentId()
    {
        var expectedIncidentId = Guid.NewGuid();

        var maintenance = new Maintenance
        {
            IncidentId = expectedIncidentId
        };

        Assert.AreEqual(expectedIncidentId, maintenance.IncidentId);
    }

    [TestMethod]
    public void Maintenance_GeneratedIncident_ShouldBeNullable()
    {
        var maintenance = new Maintenance();

        Assert.IsNull(maintenance.IncidentId);
    }

    [TestMethod]
    public void Maintenance_CanSetGeneratedIncident()
    {
        var incident = new Incident("Mantenimiento preventivo");

        var maintenance = new Maintenance
        {
            Incident = incident
        };

        Assert.IsNotNull(maintenance.Incident);
        Assert.AreEqual(incident.Reason, maintenance.Incident.Reason);
    }

    [TestMethod]
    public void ScheduledEnd_ShouldBeCalculatedCorrectly()
    {
        var startDateTime = new DateTimeOffset(2026, 10, 20, 14, 30, 0, TimeSpan.Zero);
        var duration = TimeSpan.FromHours(3);

        var maintenance = new Maintenance
        {
            ScheduledStart = startDateTime,
            EstimatedDuration = duration
        };

        var expectedEnd = new DateTimeOffset(2026, 10, 20, 17, 30, 0, TimeSpan.Zero);
        Assert.AreEqual(expectedEnd, maintenance.ScheduledEnd);
    }

    [TestMethod]
    public void ScheduledEnd_WithMinutes_ShouldCalculateCorrectly()
    {
        var startDateTime = new DateTimeOffset(2026, 10, 20, 9, 15, 0, TimeSpan.Zero);
        var duration = new TimeSpan(2, 45, 0);

        var maintenance = new Maintenance
        {
            ScheduledStart = startDateTime,
            EstimatedDuration = duration
        };

        var expectedEnd = new DateTimeOffset(2026, 10, 20, 12, 0, 0, TimeSpan.Zero);
        Assert.AreEqual(expectedEnd, maintenance.ScheduledEnd);
    }
}
