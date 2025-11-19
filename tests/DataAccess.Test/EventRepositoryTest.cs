using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;
using Domain.Enums;

namespace DataAccess.Test;

[TestClass]
public class EventRepositoryTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private EventRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new EventRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void Add_ShouldAssignId()
    {
        var @event = new Event();

        _repository.Add(@event);

        Assert.AreNotEqual(Guid.Empty, @event.EventId);
    }

    [TestMethod]
    public void Add_ShouldPersistEvent()
    {
        var @event = new Event();

        _repository.Add(@event);
        _repository.Save();

        var stored = _repository.GetById(@event.EventId);
        Assert.IsNotNull(stored);
        Assert.AreEqual(@event.Name, stored.Name);
    }

    [TestMethod]
    public void GetAll_WhenNoEvents_ShouldReturnEmpty()
    {
        var all = _repository.GetAll();

        Assert.AreEqual(0, all.Count());
    }

    [TestMethod]
    public void GetAll_WhenEventsExist_ShouldReturnAllEvents()
    {
        var a = new Event { Name = "Event A" };
        var b = new Event() { Name = "Event B" };
        var c = new Event() { Name = "Event C" };
        _repository.Add(a);
        _repository.Add(b);
        _repository.Add(c);
        _repository.Save();

        var all = _repository.GetAll();

        Assert.AreEqual(3, all.Count());
        Assert.AreEqual(1, all.Count(x => x.Name is "Event A"));
        Assert.AreEqual(1, all.Count(x => x.Name is "Event B"));
        Assert.AreEqual(1, all.Count(x => x.Name is "Event C"));
    }

    [TestMethod]
    public void GetAll_WhenPredicate_ShouldReturnFilteredEvents()
    {
        var a = new Event { Name = "Event A", Capacity = 99 };
        var b = new Event() { Name = "Event B", Capacity = 100 };
        var c = new Event() { Name = "Event C", Capacity = 101 };
        _repository.Add(a);
        _repository.Add(b);
        _repository.Add(c);
        _repository.Save();

        var filtered = _repository.GetAll(e => e.Capacity >= 100);
        Assert.AreEqual(2, filtered.Count());
        Assert.IsTrue(filtered.All(e => e.Capacity >= 100));
    }

    [TestMethod]
    public void GetById_WhenExists_ShouldReturnEvent()
    {
        var e = new Event();
        _repository.Add(e);
        _repository.Save();

        var found = _repository.GetById(e.EventId);

        Assert.IsNotNull(found);
        Assert.AreEqual(e.EventId, found.EventId);
    }

    [TestMethod]
    public void GetById_WhenNotExists_ShouldReturnNull()
    {
        var missingId = Guid.NewGuid();

        var found = _repository.GetById(missingId);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void Update_ShouldPersistModifiedValues()
    {
        var e = new Event();
        _repository.Add(e);
        _repository.Save();

        e.Name = "Updated";
        _repository.Update(e);
        _repository.Save();

        var stored = _repository.GetById(e.EventId);
        Assert.IsNotNull(stored);
        Assert.AreEqual("Updated", stored.Name);
    }

    [TestMethod]
    public void Delete_WhenEventExists_ShouldRemoveAfterSave()
    {
        var e = new Event();
        _repository.Add(e);

        _repository.Delete(e.EventId);
        _repository.Save();

        var found = _repository.GetById(e.EventId);
        Assert.IsNull(found);
        Assert.AreEqual(0, _repository.GetAll().Count());
    }

    [TestMethod]
    public void Delete_WhenEventDoesNotExist_ShouldNotAffectOthers()
    {
        var existing = new Event();
        _repository.Add(existing);
        var missingId = Guid.NewGuid();

        _repository.Delete(missingId);
        _repository.Save();

        Assert.AreEqual(1, _repository.GetAll().Count());
        Assert.IsNotNull(_repository.GetById(existing.EventId));
    }

    [TestMethod]
    public void Save_ShouldPersistPendingChanges()
    {
        var e = new Event();
        _repository.Add(e);

        _repository.Save();

        var found = _repository.GetById(e.EventId);
        Assert.IsNotNull(found);
    }

    [TestMethod]
    public void GetById_WhenEventHasAttractions_ShouldReturnEventWithAttractions()
    {
        var @event = new Event { Name = "Haunted House" };
        var attraction = new Attraction("Lights failure", AttractionType.Show, 2, 2, "description");
        @event.Attractions.Add(attraction);
        _repository.Add(@event);
        _repository.Save();

        var stored = _repository.GetById(@event.EventId);

        Assert.IsNotNull(stored);
        Assert.AreEqual("Haunted House", stored.Name);
        Assert.AreEqual(1, stored.Attractions.Count);
        Assert.AreEqual("Lights failure", stored.Attractions.First().Name);
    }
}
