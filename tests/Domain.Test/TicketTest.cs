using Domain.Enums;

namespace Domain.Test;

[TestClass]
public class TicketTest
{
    private static readonly Guid _defaultOwnerId = Guid.NewGuid();
    private Ticket _ticket = null!;

    [TestInitialize]
    public void Setup()
    {
        _ticket = new Ticket
        {
            OwnerId = _defaultOwnerId,
        };
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Ticket>(_ticket);
    }

    [TestMethod]
    public void IdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _ticket.TicketId);
    }

    [TestMethod]
    public void IdSetter_ShouldModifyTheValue()
    {
        var newId = Guid.NewGuid();
        _ticket.TicketId = newId;
        Assert.AreEqual(newId, _ticket.TicketId);
    }

    [TestMethod]
    public void OwnerIdGetter_ShouldReturnValueSetInInitializer()
    {
        Assert.AreEqual(_defaultOwnerId, _ticket.OwnerId);
    }

    [TestMethod]
    public void OwnerIdSetter_ShouldModifyTheValue()
    {
        var newOwnerId = Guid.NewGuid();
        _ticket.OwnerId = newOwnerId;
        Assert.AreEqual(newOwnerId, _ticket.OwnerId);
    }

    [TestMethod]
    public void VisitDateGetter_WhenNotSet_ShouldReturnCurrentDate()
    {
        var now = DateTimeOffset.Now;
        var difference = now - _ticket.VisitDate;
        Assert.IsTrue(difference < TimeSpan.FromSeconds(1));
    }

    [TestMethod]
    public void TypeGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(TicketType.QR, _ticket.Type);
    }

    [TestMethod]
    public void TypeSetter_ShouldModifyTheValue()
    {
        _ticket.Type = TicketType.NFC;
        Assert.AreEqual(TicketType.NFC, _ticket.Type);
    }

    [TestMethod]
    public void ProvidesAccessToAttraction_ShouldReturnTrue()
    {
        var attraction = new Attraction
        {
            AttractionId = Guid.NewGuid(),
            Name = "Attraction name",
            Description = "Attraction description",
            IsActive = true
        };

        var result = _ticket.ProvidesAccessToAttraction(attraction);
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void PointMultipler_ShouldReturn1()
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
    public void IsValidForDate_WhenSameDate_ShouldReturnTrue()
    {
        var date = DateTimeOffset.Now;
        var ticket = new Ticket
        {
            OwnerId = Guid.NewGuid(),
            VisitDate = date
        };
        Assert.IsTrue(ticket.IsValidForDate(date));
    }

    [TestMethod]
    public void IsValidForDate_WhenDifferentDate_ShouldReturnFalse()
    {
        var date = DateTimeOffset.Now;
        var ticket = new Ticket
        {
            OwnerId = Guid.NewGuid(),
            VisitDate = date
        };
        var differentDate = date.AddDays(1);
        Assert.IsFalse(ticket.IsValidForDate(differentDate));
    }
}
