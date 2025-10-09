namespace Domain.Test;

[TestClass]
public class SpecialEventTicketTest
{
    private SpecialEventTicket _ticket = null!;

    [TestInitialize]
    public void Setup()
    {
        var owner = new User("Test", "User", "test@mail.com", "password", DateTime.Now.AddYears(-20))
        {
            UserId = Guid.NewGuid(),
            FirstName = "Test",
            LastName = "User",
            BirthDate = DateTime.Now.AddYears(-20),
            Email = "test@example.com"
        };

        var @event = new Event();
        _ticket = new SpecialEventTicket
        {
            TicketId = Guid.NewGuid(),
            OwnerId = owner.UserId,
            VisitDate = DateTimeOffset.Now.AddDays(1),
            Type = Enums.TicketType.QR,
            Event = @event
        };
    }

    [TestMethod]
    public void Constructor_ShouldInitializeInstance()
    {
        Assert.IsInstanceOfType<SpecialEventTicket>(_ticket);
    }

    [TestMethod]
    public void EventIdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _ticket.EventId);
    }

    [TestMethod]
    public void EventIdSetter_ShouldModifyTheValue()
    {
        var newEventId = Guid.NewGuid();
        _ticket.EventId = newEventId;
        Assert.AreEqual(newEventId, _ticket.EventId);
    }

    [TestMethod]
    public void ProvidesAccessToAttraction_WhenNotIncluded_ShouldReturnFalse()
    {
        var attraction = new Attraction
        {
            AttractionId = Guid.NewGuid(),
            Name = "Attraction name",
            Description = "Attraction description",
            IsActive = true
        };

        Assert.IsFalse(_ticket.ProvidesAccessToAttraction(attraction));
    }

    [TestMethod]
    public void ProvidesAccessToAttraction_WhenIncluded_ShouldReturnTrue()
    {
        var attraction = new Attraction
        {
            AttractionId = Guid.NewGuid(),
            Name = "Attraction name",
            Description = "Attraction description",
            IsActive = true
        };

        _ticket.Event.AddAttraction(attraction);

        Assert.IsTrue(_ticket.ProvidesAccessToAttraction(attraction));
    }

    [TestMethod]
    public void PointMultipler_WhenIncludedAttraction_ShouldReturn3()
    {
        var attraction = new Attraction
        {
            AttractionId = Guid.NewGuid(),
            Name = "Attraction name",
            Description = "Attraction description",
            IsActive = true
        };

        _ticket.Event.AddAttraction(attraction);

        Assert.AreEqual(3, _ticket.PointMultipler(attraction));
    }

    [TestMethod]
    public void PointMultipler_WhenNotIncludedAttraction_ShouldReturn1()
    {
        var attraction = new Attraction
        {
            AttractionId = Guid.NewGuid(),
            Name = "Attraction name",
            Description = "Attraction description",
            IsActive = true
        };

        Assert.AreEqual(1, _ticket.PointMultipler(attraction));
    }

    [TestMethod]
    public void IsValidForDate_WhenWithinEventDuration_ShouldReturnTrue()
    {
        var eventDate = _ticket.Event.Date;
        var withinEventDuration = eventDate.AddHours(2);
        Assert.IsTrue(_ticket.IsValidForDate(withinEventDuration));
    }

    [TestMethod]
    public void IsValidForDate_WhenOutsideEventDuration_ShouldReturnFalse()
    {
        var eventDate = _ticket.Event.Date;
        var outsideEventDuration = eventDate.AddHours(5);
        Assert.IsFalse(_ticket.IsValidForDate(outsideEventDuration));
    }

    [TestMethod]
    public void IsValidForDate_WhenOnVisitDate_ShouldReturnTrue()
    {
        var visitDate = _ticket.VisitDate;
        Assert.IsTrue(_ticket.IsValidForDate(visitDate));
    }
}
