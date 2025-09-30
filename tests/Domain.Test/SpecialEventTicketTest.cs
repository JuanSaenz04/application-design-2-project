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

        _ticket = new SpecialEventTicket
        {
            TicketId = Guid.NewGuid(),
            OwnerId = owner.UserId,
            VisitDate = DateTimeOffset.Now.AddDays(1),
            Type = Enums.TicketType.QR
        };
    }

    [TestMethod]
    public void Constructor_ShouldInitializeInstance()
    {
        Assert.IsInstanceOfType<SpecialEventTicket>(_ticket);
    }

    [TestMethod]
    public void Constructor_ShouldInitializeIncludedAttractions()
    {
        Assert.IsNotNull(_ticket.IncludedAttractions);
        Assert.AreEqual(0, _ticket.IncludedAttractionsCount);
    }

    [TestMethod]
    public void AddAttraction_ShouldAddAttraction()
    {
        var attraction = new Attraction
        {
            AttractionId = Guid.NewGuid(),
            Name = "Attraction name",
            Description = "Attraction description",
            IsActive = true
        };

        _ticket.AddAttraction(attraction);

        Assert.AreEqual(1, _ticket.IncludedAttractionsCount);
        Assert.IsTrue(_ticket.IncludesAttraction(attraction));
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
    public void RemoveAttraction_ShouldRemoveAttraction()
    {
        var attraction = new Attraction
        {
            AttractionId = Guid.NewGuid(),
            Name = "Attraction name",
            Description = "Attraction description",
            IsActive = true
        };

        _ticket.AddAttraction(attraction);
        Assert.AreEqual(1, _ticket.IncludedAttractionsCount);

        _ticket.RemoveAttraction(attraction);
        Assert.AreEqual(0, _ticket.IncludedAttractionsCount);
        Assert.IsFalse(_ticket.IncludesAttraction(attraction));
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

        _ticket.AddAttraction(attraction);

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

        _ticket.AddAttraction(attraction);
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
}
