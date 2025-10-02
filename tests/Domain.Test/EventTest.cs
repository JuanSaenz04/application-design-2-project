namespace Domain.Test;

[TestClass]
public class EventTest
{
    private Event _event = new();

    [TestInitialize]
    public void Setup()
    {
        _event = new();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Event>(_event);
    }

    [TestMethod]
    public void Name_Default_ReturnsEmptyString()
    {
        Assert.AreEqual(string.Empty, _event.Name);
    }

    [TestMethod]
    public void NameSetter_ShouldModifyTheValue()
    {
        const string newNameValue = "New name";
        _event.Name = newNameValue;
        Assert.AreEqual(newNameValue, _event.Name);
    }

    [TestMethod]
    public void Date_Default_ReturnsTodaysDate()
    {
        Assert.AreEqual(DateTime.Today, _event.Date);
    }

    [TestMethod]
    public void DateSetter_ShouldModifyTheValue()
    {
        DateTime newDateValue = DateTime.Today.AddDays(1);
        _event.Date = newDateValue;
        Assert.AreEqual(newDateValue, _event.Date);
    }

    [TestMethod]
    public void Time_Default_ReturnsZero()
    {
        Assert.AreEqual(TimeSpan.Zero, _event.Time);
    }

    [TestMethod]
    public void TimeSetter_ShouldModifyTheValue()
    {
        TimeSpan newTimeValue = TimeSpan.Zero.Add(new TimeSpan(1, 0, 0));
        _event.Time = newTimeValue;
        Assert.AreEqual(newTimeValue, _event.Time);
    }

    [TestMethod]
    public void Capacity_Default_Returns0()
    {
        Assert.AreEqual(0, _event.Capacity);
    }

    [TestMethod]
    public void CapacitySetter_ShouldModifyTheValue()
    {
        const int newCapacityValue = 100;
        _event.Capacity = newCapacityValue;
        Assert.AreEqual(newCapacityValue, _event.Capacity);
    }

    [TestMethod]
    public void AdditionalCost_Default_Returns0()
    {
        Assert.AreEqual(0, _event.AdditionalCost);
    }

    [TestMethod]
    public void AdditionalCostSetter_ShouldModifyTheValue()
    {
        const int newAdditionalCostValue = 100;
        _event.AdditionalCost = newAdditionalCostValue;
        Assert.AreEqual(newAdditionalCostValue, _event.AdditionalCost);
    }

    [TestMethod]
    public void Attractions_Default_ReturnsEmptyAttractionsList()
    {
        CollectionAssert.AreEqual(new List<Attraction>(), _event.Attractions.ToList());
    }

    [TestMethod]
    public void IdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _event.EventId);
    }

    [TestMethod]
    public void IdSetter_ShouldModifyTheValue()
    {
        var newId = Guid.NewGuid();
        _event.EventId = newId;
        Assert.AreEqual(newId, _event.EventId);
    }

    [TestMethod]
    public void ConstructorWithParameters_ShouldCreateInstance()
    {
        var name = "Evento loco";
        var date = DateTime.Today;
        var time = TimeSpan.Zero;
        var capacity = 100;
        var additionalCost = 50;

        _event.Name = name;
        _event.Date = date;
        _event.Time = time;
        _event.Capacity = capacity;
        _event.AdditionalCost = additionalCost;

        var event2 = new Event(name, date, time, capacity, additionalCost);
        Assert.IsTrue(_event.Name == event2.Name && _event.Date == event2.Date && _event.Time == event2.Time && _event.Capacity == event2.Capacity && _event.AdditionalCost == event2.AdditionalCost);
    }

    [TestMethod]
    public void AddAttraction_AddsAttractionCorrectly()
    {
        var attraction = new Attraction();

        _event.AddAttraction(attraction);

        Assert.IsTrue(_event.Attractions.Contains(attraction));
    }

    [TestMethod]
    public void AddAttraction_DoesntAddRepeatedAttractions()
    {
        var attraction = new Attraction();

        _event.AddAttraction(attraction);
        _event.AddAttraction(attraction);

        Assert.IsTrue(_event.Attractions.Contains(attraction) && _event.Attractions.Count == 1);
    }

    [TestMethod]
    public void DeleteAttraction_DeletesAttractionCorrectly()
    {
        var attraction = new Attraction();

        _event.AddAttraction(attraction);
        _event.DeleteAttraction(attraction);

        Assert.IsTrue(!_event.Attractions.Contains(attraction));
    }

    [TestMethod]
    public void ContainsAttraction_ReturnsTrueIfAttractionIsInEvent()
    {
        var attraction = new Attraction();

        _event.AddAttraction(attraction);

        Assert.IsTrue(_event.ContainsAttraction(attraction));
    }

    [TestMethod]
    public void ContainsAttraction_ReturnsFalseIfAttractionIsNotInEvent()
    {
        var attraction = new Attraction();

        Assert.IsFalse(_event.ContainsAttraction(attraction));
    }
}
