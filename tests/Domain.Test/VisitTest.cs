namespace Domain.Test;

[TestClass]
public class VisitTest
{
    private Visit _visit = null!;

    [TestInitialize]
    public void Setup()
    {
        var testUser = new User("Test", "User", "test@mail.com", "password", DateTimeOffset.Now.AddYears(-20))
        {
            UserId = Guid.NewGuid()
        };
        var testTicket = new Ticket
        {
            OwnerId = testUser.UserId,
            Owner = testUser
        };
        _visit = new Visit(DateTime.Today, DateTime.Today, new Attraction(), testTicket, testUser);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Visit>(_visit);
    }

    [TestMethod]
    public void IdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _visit.VisitId);
    }

    [TestMethod]
    public void IdSetter_ShouldModifyTheValue()
    {
        var newId = Guid.NewGuid();
        _visit.VisitId = newId;
        Assert.AreEqual(newId, _visit.VisitId);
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
    public void UserIdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _visit.UserId);
    }

    [TestMethod]
    public void UserIdSetter_ShouldModifyTheValue()
    {
        var newUserId = Guid.NewGuid();
        _visit.UserId = newUserId;
        Assert.AreEqual(newUserId, _visit.UserId);
    }

    [TestMethod]
    public void TicketIdGetter_WhenNotSet_ShouldReturnDefaultValue()
    {
        Assert.AreEqual(Guid.Empty, _visit.TicketId);
    }

    [TestMethod]
    public void TicketIdSetter_ShouldModifyTheValue()
    {
        var newTicketId = Guid.NewGuid();
        _visit.TicketId = newTicketId;
        Assert.AreEqual(newTicketId, _visit.TicketId);
    }

    [TestMethod]
    public void VisitExitDate_ShouldBeNullable()
    {
        var visit = new Visit(DateTime.Today, null, new Attraction(), new Ticket { OwnerId = Guid.NewGuid(), Owner = new User("Juan", "Perez", "juan@gmail.com", "hola", DateTime.Today) }, new User("Juan", "Perez", "juan@gmail.com", "hola", DateTime.Today));
        Assert.IsNull(visit.ExitTime);
    }

    [TestMethod]
    public void AccountedForPoints_Default_ShouldBeFalse()
    {
        Assert.IsFalse(_visit.AccountedForPoints);
    }

    [TestMethod]
    public void AccountedForPointsSetter_ShouldModifyTheValue()
    {
        _visit.AccountedForPoints = true;
        Assert.IsTrue(_visit.AccountedForPoints);
    }
}
