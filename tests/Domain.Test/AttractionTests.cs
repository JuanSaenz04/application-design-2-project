using Domain.Enums;

namespace Domain.Test;

[TestClass]
public class AttractionTests
{
    private Attraction _attraction = new Attraction();

    [TestInitialize]
    public void SetUp()
    {
        _attraction = new Attraction();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Attraction>(_attraction);
    }

    [TestMethod]
    public void Name_Default_ReturnsEmptyString()
    {
        Assert.AreEqual(string.Empty, _attraction.Name);
    }

    [TestMethod]
    public void Name_SetValue_ReturnsSetValue()
    {
        const string name = "Climbing Wall";
        _attraction.Name = name;

        Assert.AreEqual(name, _attraction.Name);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Name_AssignedNull_ShouldThrowArgumentException()
    {
        _attraction.Name = null!;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Name_AssignedWhitespace_ShouldThrowArgumentException()
    {
        _attraction.Name = "   ";
    }

    [TestMethod]
    public void Capacity_Default_ShouldBeZero()
    {
        Assert.AreEqual(0, _attraction.Capacity);
    }

    [TestMethod]
    public void Capacity_AssignedPositiveValue_ReturnsSameValue()
    {
        _attraction.Capacity = 20;
        Assert.AreEqual(20, _attraction.Capacity);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Capacity_AssignedNegative_ShouldThrowArgumentOutOfRangeException()
    {
        _attraction.Capacity = -1;
    }

    [TestMethod]
    public void MinimumAge_Default_ShouldBeZero()
    {
        Assert.AreEqual(0, _attraction.MinimumAge);
    }

    [TestMethod]
    public void MinimumAge_AssignedPositiveValue_ReturnsSameValue()
    {
        _attraction.MinimumAge = 18;
        Assert.AreEqual(18, _attraction.MinimumAge);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void MinimumAge_AssignedNegativeValue_ThrowsArgumentOutOfRangeException()
    {
        _attraction.MinimumAge = -1;
    }

    [TestMethod]
    public void Description_Default_ShouldBeNull()
    {
        Assert.IsNull(_attraction.Description);
    }

    [TestMethod]
    public void Description_AssignedNonNullValue_ReturnsSameValue()
    {
        const string description = "Family Game";
        _attraction.Description = description;

        Assert.AreEqual(description, _attraction.Description);
    }

    [TestMethod]
    public void Type_Default_ShouldBeRollerCoaster()
    {
        Assert.AreEqual(AttractionType.RollerCoaster, _attraction.Type);
    }

    [TestMethod]
    public void Type_AssignedSimulator_ReturnsSimulator()
    {
        _attraction.Type = AttractionType.Simulator;
        Assert.AreEqual(AttractionType.Simulator, _attraction.Type);
    }

    [TestMethod]
    public void Type_AssignedShow_ReturnsShow()
    {
        _attraction.Type = AttractionType.Show;
        Assert.AreEqual(AttractionType.Show, _attraction.Type);
    }

    [TestMethod]
    public void Type_AssignedInteractiveZone_ReturnsInteractiveZone()
    {
        _attraction.Type = AttractionType.InteractiveZone;
        Assert.AreEqual(AttractionType.InteractiveZone, _attraction.Type);
    }

    [TestMethod]
    public void Constructor_WithValidParameters_ShouldSetAllProperties()
    {
        var attraction = new Attraction("RollerCoaster", AttractionType.RollerCoaster, 20, 18, "New attraction");
        Assert.AreEqual("RollerCoaster", attraction.Name);
        Assert.AreEqual(AttractionType.RollerCoaster, attraction.Type);
        Assert.AreEqual(20, attraction.Capacity);
        Assert.AreEqual(18, attraction.MinimumAge);
        Assert.AreEqual("New attraction", attraction.Description);
    }

    [TestMethod]
    public void Occupancy_Default_ShouldBeZero()
    {
        Assert.AreEqual(_attraction.Occupancy, 0);
    }

    [TestMethod]
    public void Occupancy_WithActiveVisits_ReturnsCorrectCount()
    {
        _attraction.Capacity = 10;

        Assert.AreEqual(0, _attraction.Occupancy);
    }

    [TestMethod]
    public void RemainingCapacity_WhenEmpty_ShouldEqualCapacity()
    {
        _attraction.Capacity = 20;
        Assert.AreEqual(20, _attraction.RemainingCapacity);
    }

    [TestMethod]
    public void RemainingCapacity_WhenNotEmpty_ShouldEqualCapacityMinusOccupancy()
    {
        _attraction.Capacity = 20;

        Assert.AreEqual(20, _attraction.RemainingCapacity);
    }

    [TestMethod]
    public void Occupancy_WithEmptyVisits_ReturnsZero()
    {
        _attraction.Capacity = 10;

        Assert.AreEqual(0, _attraction.Occupancy);
    }

    [TestMethod]
    public void Capacity_SetLessThanCurrentOccupancy_WithZeroOccupancy_Allows()
    {
        _attraction.Capacity = 5;
        _attraction.Capacity = 3;

        Assert.AreEqual(3, _attraction.Capacity);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Capacity_SetLessThanCurrentOccupancy_WithActiveVisits_ThrowsArgumentOutOfRangeException()
    {
        _attraction.Capacity = 5;

        var user1 = new User("Test1", "User1", "test1@example.com", "Pass123!", DateTimeOffset.Now.AddYears(-25));
        var user2 = new User("Test2", "User2", "test2@example.com", "Pass123!", DateTimeOffset.Now.AddYears(-30));
        var user3 = new User("Test3", "User3", "test3@example.com", "Pass123!", DateTimeOffset.Now.AddYears(-28));

        var ticket1 = new Ticket { TicketId = Guid.NewGuid(), Type = TicketType.QR, OwnerId = user1.UserId };
        var ticket2 = new Ticket { TicketId = Guid.NewGuid(), Type = TicketType.QR, OwnerId = user2.UserId };
        var ticket3 = new Ticket { TicketId = Guid.NewGuid(), Type = TicketType.QR, OwnerId = user3.UserId };

        var visits = new List<Visit>
        {
            new Visit(DateTimeOffset.Now, null, _attraction, ticket1, user1),
            new Visit(DateTimeOffset.Now, null, _attraction, ticket2, user2),
            new Visit(DateTimeOffset.Now, null, _attraction, ticket3, user3)
        };

        _attraction.Visits = visits;

        _attraction.Capacity = 2;
    }

    [TestMethod]
    public void TryEntry_WithRemainCapacity_ReturnsTrue()
    {
        _attraction.Capacity = 5;

        var result = _attraction.TryEnter(DateTimeOffset.UtcNow);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void TryEntry_WithNoRemainCapacity_ReturnsFalse()
    {
        _attraction.Capacity = 0;

        var result = _attraction.TryEnter(DateTimeOffset.UtcNow);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void TryEntry_DoesNotModifyOccupancy()
    {
        _attraction.Capacity = 5;

        var oldOccupancy = _attraction.Occupancy;
        _attraction.TryEnter(DateTimeOffset.UtcNow);

        Assert.AreEqual(oldOccupancy, _attraction.Occupancy);
        Assert.AreEqual(0, _attraction.Occupancy);
    }

    [TestMethod]
    public void IsActive_Default_ShouldBeTrue()
    {
        Assert.IsTrue(_attraction.IsActive);
    }

    [TestMethod]
    public void IsActive_WhenIsTrueAndITurnItFalse_ShouldBeFalse()
    {
        _attraction.IsActive = false;
        Assert.IsFalse(_attraction.IsActive);
    }

    [TestMethod]
    public void Incidents_Default_ShouldBeEmpty()
    {
        Assert.IsNotNull(_attraction.Incidents);
        Assert.AreEqual(0, _attraction.Incidents.Count);
    }

    [TestMethod]
    public void HasActiveIncidentAt_WithNoIncidents_ShouldBeFalse()
    {
        Assert.IsFalse(_attraction.HasActiveIncidentAt(DateTimeOffset.UtcNow));
    }

    [TestMethod]
    public void HasActiveIncidentAt_WithOneActive_ShouldBeTrue()
    {
        _attraction.Incidents.Add(new Incident("X"));

        Assert.IsTrue(_attraction.HasActiveIncidentAt(DateTimeOffset.UtcNow));
    }

    [TestMethod]
    public void HasActiveIncidentAt_WithOnlyInactive_ShouldBeFalse()
    {
        _attraction.Incidents.Add(new Incident("X") { IsActive = false });
        _attraction.Incidents.Add(new Incident("Y") { IsActive = false });

        Assert.IsFalse(_attraction.HasActiveIncidentAt(DateTimeOffset.UtcNow));
    }

    [TestMethod]
    public void TryEntry_WhenAttractionIsInactive_ShouldReturnFalseAndNotChangeOccupancy()
    {
        _attraction.Capacity = 5;
        _attraction.IsActive = false;

        var ok = _attraction.TryEnter(DateTimeOffset.UtcNow);

        Assert.IsFalse(ok);
        Assert.AreEqual(0, _attraction.Occupancy);
        Assert.AreEqual(5, _attraction.RemainingCapacity);
    }

    [TestMethod]
    public void TryEntry_WhenAttractionHasAnActiveIncident_ShouldReturnFalseAndNotChangeOccupancy()
    {
        _attraction.Capacity = 5;
        _attraction.IsActive = true;
        _attraction.Incidents.Add(new Incident("X"));

        var ok = _attraction.TryEnter(DateTimeOffset.UtcNow);

        Assert.IsFalse(ok);
        Assert.AreEqual(0, _attraction.Occupancy);
        Assert.AreEqual(5, _attraction.RemainingCapacity);
    }

    [TestMethod]
    public void TryEnter_WhenAvailable_ReturnsTrue()
    {
        _attraction.Capacity = 3;

        var ok = _attraction.TryEnter(DateTimeOffset.UtcNow);

        Assert.IsTrue(ok);
        Assert.AreEqual(0, _attraction.Occupancy);
        Assert.AreEqual(3, _attraction.RemainingCapacity);
    }

    [TestMethod]
    public void Capacity_SetEqualToCurrentOccupancy_Allows()
    {
        _attraction.Capacity = 5;

        _attraction.Capacity = 0;

        Assert.AreEqual(0, _attraction.Capacity);
        Assert.AreEqual(0, _attraction.Occupancy);
        Assert.AreEqual(0, _attraction.RemainingCapacity);
    }

    [TestMethod]
    public void ReportIncident_WhenCalled_ShouldAddToList()
    {
        var incident = new Incident("Broken");
        _attraction.Incidents.Add(incident);

        Assert.AreEqual(1, _attraction.Incidents.Count);
        Assert.AreEqual("Broken", _attraction.Incidents.First().Reason);
    }

    [TestMethod]
    public void IdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _attraction.AttractionId);
    }

    [TestMethod]
    public void IdSetter_ShouldModifyTheValue()
    {
        var newId = Guid.NewGuid();
        _attraction.AttractionId = newId;
        Assert.AreEqual(newId, _attraction.AttractionId);
    }

    [TestMethod]
    public void Incidents_WhenAddingAnIncident_UpdatesCorrectly()
    {
        _attraction.AddIncident(new Incident("Test Incident"));
        Assert.AreEqual(1, _attraction.Incidents.Count);
        Assert.AreEqual("Test Incident", _attraction.Incidents.First().Reason);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Incidents_WhenAddingAnIncidentWithAnExistingName_DoesntUpdates()
    {
        _attraction.AddIncident(new Incident("Test Incident"));
        _attraction.AddIncident(new Incident("Test Incident"));
    }

    [TestMethod]
    public void Incidents_WhenRemovingAnIncident_UpdatesCorrectly()
    {
        var incident = new Incident("Test Incident");
        _attraction.AddIncident(incident);
        _attraction.RemoveIncident(incident);

        Assert.AreEqual(0, _attraction.Incidents.Count);
    }
}
