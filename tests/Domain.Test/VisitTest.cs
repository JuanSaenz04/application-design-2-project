namespace Domain.Test;

[TestClass]
public class VisitTest
{
    private Visit _visit = null!;

    [TestInitialize]
    public void Setup()
    {
        var visitor = new User("Juan", "Perez", "mail@test.com", "password", new DateTime(2000, 1, 1));
        _visit = new Visit(new Ticket { OwnerId = default, Owner = visitor });
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Visit>(_visit);
    }

    [TestMethod]
    public void EntryTime_Default_ReturnsTodaysDate()
    {
        Assert.AreEqual(DateTime.Today, _visit.EntryTime);
    }

    [TestMethod]
    public void EntryTimeSetter_ShouldModifyTheValue()
    {
        var newEntryTime = DateTime.Today.AddDays(1);
        _visit.EntryTime = newEntryTime;
        Assert.AreEqual(newEntryTime, _visit.EntryTime);
    }

    [TestMethod]
    public void ExitTime_Default_ReturnsTodaysDate()
    {
        Assert.AreEqual(DateTime.Today, _visit.ExitTime);
    }

    [TestMethod]
    public void ExitTimeSetter_ShouldModifyTheValue()
    {
        var newExitTime = DateTime.Today.AddDays(1);
        _visit.ExitTime = newExitTime;
        Assert.AreEqual(newExitTime, _visit.ExitTime);
    }

    [TestMethod]
    public void AttractionVisitedSetter_ShouldSetTheAttractionVisited()
    {
        var attraction = new Attraction();

        _visit.AttractionVisited = attraction;

        Assert.AreEqual(attraction, _visit.AttractionVisited);
    }

    [TestMethod]
    public void TicketUsedSetter_ShouldSetTheTicketUsed()
    {
        var ticket = new Ticket { OwnerId = Guid.NewGuid(), Owner = new User("Juan", "Perez", "juan@gmail.com", "hola", DateTime.Today) };

        _visit.TicketUsed = ticket;

        Assert.AreEqual(ticket, _visit.TicketUsed);
    }

    [TestMethod]
    public void VisitorSetter_ShouldSetTheVisitor()
    {
        var vistor = new User("Juan", "Perez", "juan@gmail.com", "hola", DateTime.Today);

        _visit.Visitor = vistor;

        Assert.AreEqual(vistor, _visit.Visitor);
    }

    [TestMethod]
    public void IdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _visit.UserId);
    }

    [TestMethod]
    public void IdSetter_ShouldModifyTheValue()
    {
        var newId = Guid.NewGuid();
        _visit.UserId = newId;
        Assert.AreEqual(newId, _visit.UserId);
    }

    [TestMethod]
    public void ConstructorWithParameters_ShouldCreateInstance()
    {
        var entryTime = DateTime.Today;
        var exitTime = DateTime.Today;
        var attractionVisited = new Attraction();
        var ticketUsed = new Ticket { OwnerId = Guid.NewGuid(), Owner = new User("Juan", "Perez", "juan@gmail.com", "hola", DateTime.Today) };

        _visit.EntryTime = entryTime;
        _visit.ExitTime = exitTime;
        _visit.AttractionVisited = attractionVisited;
        _visit.TicketUsed = ticketUsed;

        var visit2 = new Visit(entryTime, exitTime, attractionVisited, ticketUsed);
        Assert.IsTrue(_visit.EntryTime == visit2.EntryTime && _visit.ExitTime == visit2.ExitTime && _visit.AttractionVisited == visit2.AttractionVisited && _visit.TicketUsed == visit2.TicketUsed);
    }
}
