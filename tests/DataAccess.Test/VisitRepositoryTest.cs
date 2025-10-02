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

    private static Visit GetTestVisit(string email = "test@mail.com")
    {
        var user = new User("Test", "User", email, "password", DateTimeOffset.Now.AddYears(-20));

        var @event = new Event();

        var ticket = new SpecialEventTicket
        {
            OwnerId = user.UserId,
            Event = @event,
        };

        return new Visit(DateTime.Today, DateTime.Today, new Attraction(), ticket, user);
    }

    [TestMethod]
    public void Add_ShouldAssignIdAndPersist()
    {
        var visit = GetTestVisit();

        _repository.Add(visit);
        _repository.Save();
        Assert.AreNotEqual(Guid.Empty, visit.VisitId);
        var stored = _repository.GetById(visit.VisitId);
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
        var v1 = GetTestVisit("test1@mail.com");
        var v2 = GetTestVisit("test2@mail.com");
        var v3 = GetTestVisit("test3@mail.com");

        _repository.Add(v1);
        _repository.Add(v2);
        _repository.Add(v3);
        _repository.Save();

        var all = _repository.GetAll();
        Assert.AreEqual(3, all.Count());
    }

    [TestMethod]
    public void GetAll_WhenPredicate_ShouldReturnFilteredVisits()
    {
        var v1 = GetTestVisit("test1@mail.com");
        var v2 = GetTestVisit("test2@mail.com");
        v1.EntryTime = DateTime.Today.AddDays(-1);

        _repository.Add(v1);
        _repository.Add(v2);
        _repository.Save();

        var filtered = _repository.GetAll(v => v.EntryTime >= DateTime.Today);
        Assert.AreEqual(1, filtered.Count());
        Assert.IsTrue(filtered.All(v => v.EntryTime >= DateTime.Today));
    }

    [TestMethod]
    public void GetById_WhenExists_ShouldReturnVisit()
    {
        var visit = GetTestVisit();
        _repository.Add(visit);
        _repository.Save();
        var found = _repository.GetById(visit.VisitId);

        Assert.IsNotNull(found);
        Assert.AreEqual(visit.VisitId, found!.VisitId);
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
        var visit = GetTestVisit();
        _repository.Add(visit);
        _repository.Save();
        visit.EntryTime = DateTime.Today.AddDays(1);
        _repository.Update(visit);
        _repository.Save();
        var stored = _repository.GetById(visit.VisitId);
        Assert.IsNotNull(stored);
        Assert.AreEqual(DateTime.Today.AddDays(1), stored!.EntryTime);
    }

    [TestMethod]
    public void Delete_WhenExists_ShouldRemoveVisit()
    {
        var visit = GetTestVisit();
        _repository.Add(visit);
        _repository.Save();
        _repository.Delete(visit.VisitId);
        _repository.Save();

        var found = _repository.GetById(visit.VisitId);
        Assert.IsNull(found);
        Assert.AreEqual(0, _repository.GetAll().Count());
    }

    [TestMethod]
    public void Delete_WhenNotExists_ShouldNotAffectOthers()
    {
        var visit = GetTestVisit();
        _repository.Add(visit);
        var missingId = Guid.NewGuid();

        _repository.Delete(missingId);
        _repository.Save();

        Assert.AreEqual(1, _repository.GetAll().Count());
        Assert.IsNotNull(_repository.GetById(visit.VisitId));
    }
}
