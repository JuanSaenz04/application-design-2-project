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
    public void Occupancy_NewValue_ChangesCorrectly()
    {
        _attraction.Capacity = 10;
        _attraction.Occupancy = 3;
        Assert.AreEqual(_attraction.Occupancy, 3);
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
        _attraction.Occupancy = 10;
        Assert.AreEqual(10, _attraction.RemainingCapacity);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Occupancy_AssignedValueGreaterThanCapacity_ShouldThrowArgumentOutOfRangeException()
    {
        _attraction.Capacity = 10;
        _attraction.Occupancy = 15;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Occupancy_AssignedNegative_ShouldThrowArgumentOutOfRangeException()
    {
        _attraction.Occupancy = -1;
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentOutOfRangeException))]
    public void Capacity_SetLessThanCurrentOccupancy_ShouldThrowArgumentOutOfRangeException()
    {
        _attraction.Capacity = 5;
        _attraction.Occupancy = 5;
        _attraction.Capacity = 3;
    }

    [TestMethod]
    public void TryEntry_WithRemainCapacity_ReturnsTrue()
    {
        _attraction.Capacity = 5;
        _attraction.Occupancy = 2;

        var result = _attraction.TryEnter();

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void TryEntry_WithNoRemainCapacity_ReturnsFalse()
    {
        _attraction.Capacity = 5;
        _attraction.Occupancy = 5;

        var result = _attraction.TryEnter();

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void TryEntry_WithValidRemainingCapacity_DecreasesRemainingCapacity()
    {
        _attraction.Capacity = 5;
        _attraction.Occupancy = 2;

        var oldRemainingCapacity = _attraction.RemainingCapacity;
        _attraction.TryEnter();

        Assert.IsTrue(_attraction.RemainingCapacity == oldRemainingCapacity - 1);
    }

    [TestMethod]
    public void Exit_WithOccupancy_DecreasesOccupancy()
    {
        _attraction.Capacity = 5;
        _attraction.Occupancy = 2;

        var oldOccupancy = _attraction.Occupancy;
        _attraction.Exit();

        Assert.AreEqual(_attraction.Occupancy, oldOccupancy - 1);
    }

    [TestMethod]
    public void Exit_WithOccupancyZero_StaysAtZero()
    {
        _attraction.Capacity = 5;
        _attraction.Occupancy = 0;

        var oldOccupancy = _attraction.Occupancy;
        _attraction.Exit();

        Assert.AreEqual(_attraction.Occupancy, oldOccupancy);
    }

    [TestMethod]
    public void Exit_WhenTryEntryBefore_DecreasesCorrectly()
    {
        _attraction.Capacity = 5;
        _attraction.Occupancy = 3;

        var oldOccupancy = _attraction.Occupancy;
        _attraction.TryEnter();
        _attraction.Exit();

        Assert.AreEqual(_attraction.Occupancy, oldOccupancy);
    }

    [TestMethod]
    public void TryEntry_WhenExitBefore_IncreasesCorrectly()
    {
        _attraction.Capacity = 5;
        _attraction.Occupancy = 3;

        var oldOccupancy = _attraction.Occupancy;
        _attraction.Exit();
        _attraction.TryEnter();

        Assert.AreEqual(_attraction.Occupancy, oldOccupancy);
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
    public void Incidences_Default_ShouldBeEmpty()
    {
        Assert.IsNotNull(_attraction.Incidences);
        Assert.AreEqual(0, _attraction.Incidences.Count);
    }

    [TestMethod]
    public void HasActiveIncidence_WithNoIncidences_ShouldBeFalse()
    {
        Assert.IsFalse(_attraction.HasActiveIncidence);
    }

    [TestMethod]
    public void HasActiveIncidence_WithOneActive_ShouldBeTrue()
    {
        _attraction.Incidences.Add(new Incidence("X"));

        Assert.IsTrue(_attraction.HasActiveIncidence);
    }

    [TestMethod]
    public void HasActiveIncidence_WithOnlyInactive_ShouldBeFalse()
    {
        _attraction.Incidences.Add(new Incidence("X") { IsActive = false });
        _attraction.Incidences.Add(new Incidence("Y") { IsActive = false });

        Assert.IsFalse(_attraction.HasActiveIncidence);
    }

    [TestMethod]
    public void TryEntry_WhenAttractionIsInactive_ShouldReturnFalseAndNotChangeOccupancy()
    {
        _attraction.Capacity = 5;
        _attraction.IsActive = false;

        var ok = _attraction.TryEnter();

        Assert.IsFalse(ok);
        Assert.AreEqual(0, _attraction.Occupancy);
        Assert.AreEqual(5, _attraction.RemainingCapacity);
    }

    [TestMethod]
    public void TryEntry_WhenAttractionHasAnActiveIncidence_ShouldReturnFalseAndNotChangeOccupancy()
    {
        _attraction.Capacity = 5;
        _attraction.IsActive = true;
        _attraction.Incidences.Add(new Incidence("X"));

        var ok = _attraction.TryEnter();

        Assert.IsFalse(ok);
        Assert.AreEqual(0, _attraction.Occupancy);
        Assert.AreEqual(5, _attraction.RemainingCapacity);
    }

    [TestMethod]
    public void TryEnter_WhenAvailable_IncrementsOccupancyAndReturnsTrue()
    {
        _attraction.Capacity = 3;
        _attraction.Occupancy = 1;

        var ok = _attraction.TryEnter();

        Assert.IsTrue(ok);
        Assert.AreEqual(2, _attraction.Occupancy);
        Assert.AreEqual(1, _attraction.RemainingCapacity);
    }

    [TestMethod]
    public void Capacity_SetEqualToCurrentOccupancy_Allows()
    {
        _attraction.Capacity = 5;
        _attraction.Occupancy = 5;

        _attraction.Capacity = 5;

        Assert.AreEqual(5, _attraction.Capacity);
        Assert.AreEqual(5, _attraction.Occupancy);
        Assert.AreEqual(0, _attraction.RemainingCapacity);
    }

    [TestMethod]
    public void ReportIncidence_WhenCalled_ShouldAddToList()
    {
        var incidence = new Incidence("Broken");
        _attraction.Incidences.Add(incidence);

        Assert.AreEqual(1, _attraction.Incidences.Count);
        Assert.AreEqual("Broken", _attraction.Incidences[0].Reason);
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
    public void Incidences_WhenAddingAnIncidence_UpdatesCorrectly()
    {
        _attraction.AddIncidence(new Incidence("Test Incidence"));
        Assert.AreEqual(1, _attraction.Incidences.Count);
        Assert.AreEqual("Test Incidence", _attraction.Incidences[0].Reason);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException))]
    public void Incidences_WhenAddingAnIncidenceWithAnExistingName_DoesntUpdates()
    {
        _attraction.AddIncidence(new Incidence("Test Incidence"));
        _attraction.AddIncidence(new Incidence("Test Incidence"));
    }

    [TestMethod]
    public void Incidences_WhenRemovingAnIncidence_UpdatesCorrectly()
    {
        var incidence = new Incidence("Test Incidence");
        _attraction.AddIncidence(incidence);
        _attraction.RemoveIncidence(incidence);

        Assert.AreEqual(1, _attraction.Incidences.Count);
        Assert.AreEqual("Test Incidence", _attraction.Incidences[0].Reason);
    }
}
