using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;

namespace DataAccess.Test;

[TestClass]
public class VisitRepositoryTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private VisitRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new VisitRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    private Visit CreateValidVisit(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();

        var attraction = new Attraction("RollerCoaster", AttractionType.RollerCoaster, 10, 10, "description");
        _context.Attractions.Add(attraction);
        _context.SaveChanges();

        var ticket = new SpecialEventTicket
        {
            OwnerId = user.UserId,
            Owner = user
        };

        var visit = new Visit
        {
            Visitor = user,
            UserId = user.UserId,
            TicketUsed = ticket,
            AttractionVisited = attraction,
            EntryTime = DateTime.Today,
            ExitTime = DateTime.Today.AddHours(2)
        };

        return visit;
    }

    [TestMethod]
    public void Add_ShouldAssignIdAndPersist()
    {
        var user = new User("John", "Doe", "john@example.com", "password123");
        var visit = CreateValidVisit(user);

        _repository.Add(visit);

        Assert.AreNotEqual(Guid.Empty, visit.UserId);
        var stored = _repository.GetById(visit.UserId);
        Assert.IsNotNull(stored);
        Assert.AreEqual(visit.EntryTime, stored!.EntryTime);
    }

    [TestMethod]
    public void GetAll_WhenNoVisits_ShouldReturnEmpty()
    {
        var all = _repository.GetAll();
        Assert.AreEqual(0, all.Count());
    }

    [TestMethod]
    public void GetAll_WhenVisitsExist_ShouldReturnAllVisits()
    {
        var user1 = new User("John", "Doe", "john1@example.com", "password123");
        var user2 = new User("John", "Doe", "john2@example.com", "password123");
        var user3 = new User("John", "Doe", "john3@example.com", "password123");
        var v1 = CreateValidVisit(user1);
        var v2 = CreateValidVisit(user2);
        var v3 = CreateValidVisit(user3);

        _repository.Add(v1);
        _repository.Add(v2);
        _repository.Add(v3);

        var all = _repository.GetAll();
        Assert.AreEqual(3, all.Count());
    }

    [TestMethod]
    public void GetById_WhenExists_ShouldReturnVisit()
    {
        var user = new User("John", "Doe", "john@example.com", "password123");
        var visit = CreateValidVisit(user);
        _repository.Add(visit);

        var found = _repository.GetById(visit.UserId);

        Assert.IsNotNull(found);
        Assert.AreEqual(visit.UserId, found!.UserId);
    }

    [TestMethod]
    public void GetById_WhenNotExists_ShouldReturnNull()
    {
        var missingId = Guid.NewGuid();
        var found = _repository.GetById(missingId);
        Assert.IsNull(found);
    }

    [TestMethod]
    public void Update_ShouldPersistChanges()
    {
        var user = new User("John", "Doe", "john@example.com", "password123");
        var visit = CreateValidVisit(user);
        _repository.Add(visit);

        visit.EntryTime = DateTime.Today.AddDays(1);
        _repository.Update(visit);

        var stored = _repository.GetById(visit.UserId);
        Assert.IsNotNull(stored);
        Assert.AreEqual(DateTime.Today.AddDays(1), stored!.EntryTime);
    }

    [TestMethod]
    public void Delete_WhenExists_ShouldRemoveVisit()
    {
        var user = new User("John", "Doe", "john@example.com", "password123");
        var visit = CreateValidVisit(user);
        _repository.Add(visit);

        _repository.Delete(visit.UserId);
        _repository.Save();

        var found = _repository.GetById(visit.UserId);
        Assert.IsNull(found);
        Assert.AreEqual(0, _repository.GetAll().Count());
    }

    [TestMethod]
    public void Delete_WhenNotExists_ShouldNotAffectOthers()
    {
        var user = new User("John", "Doe", "john@example.com", "password123");
        var visit = CreateValidVisit(user);
        _repository.Add(visit);
        var missingId = Guid.NewGuid();

        _repository.Delete(missingId);
        _repository.Save();

        Assert.AreEqual(1, _repository.GetAll().Count());
        Assert.IsNotNull(_repository.GetById(visit.UserId));
    }
}
