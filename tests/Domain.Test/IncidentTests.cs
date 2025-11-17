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

    [TestMethod]
    public void IsActiveAt_ReactiveIncidentActive_ShouldReturnTrue()
    {
        var incident = new Incident("Motor roto")
        {
            IsActive = true,
            ActiveFrom = null,
            ActiveUntil = null
        };

        var currentTime = new DateTimeOffset(2026, 10, 20, 15, 0, 0, TimeSpan.Zero);

        Assert.IsTrue(incident.IsActiveAt(currentTime));
    }

    [TestMethod]
    public void IsActiveAt_ReactiveIncidentResolved_ShouldReturnFalse()
    {
        var incident = new Incident("Motor roto")
        {
            IsActive = false,
            ActiveFrom = null,
            ActiveUntil = null
        };

        var currentTime = new DateTimeOffset(2026, 10, 20, 15, 0, 0, TimeSpan.Zero);

        Assert.IsFalse(incident.IsActiveAt(currentTime));
    }

    [TestMethod]
    public void IsActiveAt_MaintenanceFuture_ShouldReturnFalse()
    {
        var incident = new Incident("Mantenimiento preventivo")
        {
            IsActive = true,
            ActiveFrom = new DateTimeOffset(2026, 10, 25, 14, 0, 0, TimeSpan.Zero),
            ActiveUntil = new DateTimeOffset(2026, 10, 25, 17, 0, 0, TimeSpan.Zero)
        };

        var currentTime = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);

        Assert.IsFalse(incident.IsActiveAt(currentTime));
    }

    [TestMethod]
    public void IsActiveAt_MaintenanceInProgress_ShouldReturnTrue()
    {
        var incident = new Incident("Mantenimiento preventivo")
        {
            IsActive = true,
            ActiveFrom = new DateTimeOffset(2026, 10, 20, 14, 0, 0, TimeSpan.Zero),
            ActiveUntil = new DateTimeOffset(2026, 10, 20, 17, 0, 0, TimeSpan.Zero)
        };

        var currentTime = new DateTimeOffset(2026, 10, 20, 15, 30, 0, TimeSpan.Zero);

        Assert.IsTrue(incident.IsActiveAt(currentTime));
    }

    [TestMethod]
    public void IsActiveAt_MaintenancePast_ShouldReturnFalse()
    {
        var incident = new Incident("Mantenimiento preventivo")
        {
            IsActive = true,
            ActiveFrom = new DateTimeOffset(2026, 10, 15, 14, 0, 0, TimeSpan.Zero),
            ActiveUntil = new DateTimeOffset(2026, 10, 15, 17, 0, 0, TimeSpan.Zero)
        };

        var currentTime = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);

        Assert.IsFalse(incident.IsActiveAt(currentTime));
    }

    [TestMethod]
    public void IsActiveAt_MaintenanceStartingNow_ShouldReturnTrue()
    {
        var startTime = new DateTimeOffset(2026, 10, 20, 14, 0, 0, TimeSpan.Zero);

        var incident = new Incident("Mantenimiento preventivo")
        {
            IsActive = true,
            ActiveFrom = startTime,
            ActiveUntil = startTime.AddHours(3)
        };

        Assert.IsTrue(incident.IsActiveAt(startTime));
    }

    [TestMethod]
    public void IsActiveAt_MaintenanceEndingNow_ShouldReturnFalse()
    {
        var startTime = new DateTimeOffset(2026, 10, 20, 14, 0, 0, TimeSpan.Zero);
        var endTime = startTime.AddHours(3);

        var incident = new Incident("Mantenimiento preventivo")
        {
            IsActive = true,
            ActiveFrom = startTime,
            ActiveUntil = endTime
        };

        Assert.IsFalse(incident.IsActiveAt(endTime));
    }

    [TestMethod]
    public void IsActiveAt_OnlyActiveFrom_BeforeStart_ShouldReturnFalse()
    {
        var incident = new Incident("Mantenimiento sin fin")
        {
            IsActive = true,
            ActiveFrom = new DateTimeOffset(2026, 10, 25, 14, 0, 0, TimeSpan.Zero),
            ActiveUntil = null
        };

        var currentTime = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);

        Assert.IsFalse(incident.IsActiveAt(currentTime));
    }

    [TestMethod]
    public void IsActiveAt_OnlyActiveFrom_AfterStart_ShouldReturnTrue()
    {
        var incident = new Incident("Mantenimiento sin fin")
        {
            IsActive = true,
            ActiveFrom = new DateTimeOffset(2026, 10, 15, 14, 0, 0, TimeSpan.Zero),
            ActiveUntil = null
        };

        var currentTime = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);

        Assert.IsTrue(incident.IsActiveAt(currentTime));
    }

    [TestMethod]
    public void IsActiveAt_OnlyActiveUntil_BeforeEnd_ShouldReturnTrue()
    {
        var incident = new Incident("Incidente con deadline")
        {
            IsActive = true,
            ActiveFrom = null,
            ActiveUntil = new DateTimeOffset(2026, 10, 25, 17, 0, 0, TimeSpan.Zero)
        };

        var currentTime = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);

        Assert.IsTrue(incident.IsActiveAt(currentTime));
    }

    [TestMethod]
    public void IsActiveAt_OnlyActiveUntil_AfterEnd_ShouldReturnFalse()
    {
        var incident = new Incident("Incidente con deadline")
        {
            IsActive = true,
            ActiveFrom = null,
            ActiveUntil = new DateTimeOffset(2026, 10, 15, 17, 0, 0, TimeSpan.Zero)
        };

        var currentTime = new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero);

        Assert.IsFalse(incident.IsActiveAt(currentTime));
    }

    [TestMethod]
    public void IsActiveAt_IsActiveFalseWithDates_ShouldStillCheckDates()
    {
        var incident = new Incident("Mantenimiento")
        {
            IsActive = false,
            ActiveFrom = new DateTimeOffset(2026, 10, 20, 14, 0, 0, TimeSpan.Zero),
            ActiveUntil = new DateTimeOffset(2026, 10, 20, 17, 0, 0, TimeSpan.Zero)
        };

        var currentTime = new DateTimeOffset(2026, 10, 20, 15, 0, 0, TimeSpan.Zero);

        Assert.IsTrue(incident.IsActiveAt(currentTime));
    }

    [TestMethod]
    public void Maintenances_Default_ShouldBeEmptyCollection()
    {
        Assert.IsNotNull(_incident.Maintenances);
        Assert.AreEqual(0, _incident.Maintenances.Count);
    }

    [TestMethod]
    public void Maintenances_Setter_ModifiesCollection()
    {
        var maintenance = new Maintenance
        {
            Description = "Test Maintenance"
        };

        var maintenances = new List<Maintenance> { maintenance };
        _incident.Maintenances = maintenances;

        Assert.AreEqual(1, _incident.Maintenances.Count);
        Assert.AreEqual("Test Maintenance", _incident.Maintenances.First().Description);
    }
}
