namespace Domain.Test;

[TestClass]
public class VisitTest
{
    private Visit _visit = new()
    {
        TicketUsed = null
    };

    [TestInitialize]
    public void Setup()
    {
        _visit = new()
        {
            TicketUsed = null
        };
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
        var ticket = new Ticket { OwnerId = Guid.NewGuid(), Owner = new Visitor("Juan", "Perez", "juan@gmail.com", "hola", DateTime.Today) };

        _visit.TicketUsed = ticket;

        Assert.AreEqual(ticket, _visit.TicketUsed);
    }
}
