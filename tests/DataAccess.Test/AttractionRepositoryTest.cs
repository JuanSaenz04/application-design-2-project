using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;

namespace DataAccess.Test;

[TestClass]
public class AttractionRepositoryTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private AttractionRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new AttractionRepository(_context);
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
        var attraction = new Attraction();

        _repository.Add(attraction);

        Assert.AreNotEqual(Guid.Empty, attraction.AttractionId);
    }

    [TestMethod]
    public void Add_ShouldPersistAttraction()
    {
        var attraction = new Attraction();

        _repository.Add(attraction);
        _repository.Save();

        var stored = _repository.GetById(attraction.AttractionId);
        Assert.IsNotNull(stored);
        Assert.AreEqual(attraction.Name, stored.Name);
    }

    [TestMethod]
    public void GetAll_WhenNoAttractions_ShouldReturnEmpty()
    {
        var all = _repository.GetAll();

        Assert.AreEqual(0, all.Count());
    }

    [TestMethod]
    public void GetAll_WhenAttractionsExist_ShouldReturnAllAttractions()
    {
        var a = new Attraction { Name = "Attraction A" };
        var b = new Attraction() { Name = "Attraction B" };
        var c = new Attraction() { Name = "Attraction C" };
        _repository.Add(a);
        _repository.Add(b);
        _repository.Add(c);
        _repository.Save();

        var all = _repository.GetAll();

        Assert.AreEqual(3, all.Count());
        Assert.AreEqual(1, all.Count(x => x.Name is "Attraction A"));
        Assert.AreEqual(1, all.Count(x => x.Name is "Attraction B"));
        Assert.AreEqual(1, all.Count(x => x.Name is "Attraction C"));
    }

    [TestMethod]
    public void GetAll_WhenPredicate_ShouldReturnFilteredVisits()
    {
        var a = new Attraction { Name = "Attraction A", Capacity = 19 };
        var b = new Attraction() { Name = "Attraction B", Capacity = 20 };
        var c = new Attraction() { Name = "Attraction C", Capacity = 21 };
        _repository.Add(a);
        _repository.Add(b);
        _repository.Add(c);
        _repository.Save();

        var filtered = _repository.GetAll(a => a.Capacity >= 20);
        Assert.AreEqual(2, filtered.Count());
        Assert.IsTrue(filtered.All(a => a.Capacity >= 20));
    }

    [TestMethod]
    public void GetById_WhenExists_ShouldReturnAttraction()
    {
        var a = new Attraction();
        _repository.Add(a);
        _repository.Save();

        var found = _repository.GetById(a.AttractionId);

        Assert.IsNotNull(found);
        Assert.AreEqual(a.AttractionId, found.AttractionId);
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
        var a = new Attraction();
        _repository.Add(a);
        _repository.Save();

        a.Name = "Updated";
        _repository.Update(a);
        _repository.Save();

        var stored = _repository.GetById(a.AttractionId);
        Assert.IsNotNull(stored);
        Assert.AreEqual("Updated", stored.Name);
    }

    [TestMethod]
    public void Delete_WhenAttractionExists_ShouldRemoveAfterSave()
    {
        var a = new Attraction();
        _repository.Add(a);

        _repository.Delete(a.AttractionId);
        _repository.Save();

        var found = _repository.GetById(a.AttractionId);
        Assert.IsNull(found);
        Assert.AreEqual(0, _repository.GetAll().Count());
    }

    [TestMethod]
    public void Delete_WhenAttractionDoesNotExist_ShouldNotAffectOthers()
    {
        var existing = new Attraction();
        _repository.Add(existing);
        var missingId = Guid.NewGuid();

        _repository.Delete(missingId);
        _repository.Save();

        Assert.AreEqual(1, _repository.GetAll().Count());
        Assert.IsNotNull(_repository.GetById(existing.AttractionId));
    }

    [TestMethod]
    public void Save_ShouldPersistPendingChanges()
    {
        var a = new Attraction();
        _repository.Add(a);

        _repository.Save();

        var found = _repository.GetById(a.AttractionId);
        Assert.IsNotNull(found);
    }

    [TestMethod]
    public void GetById_WhenAttractionHasIncidences_ShouldReturnAttractionWithIncidences()
    {
        var attraction = new Attraction { Name = "Haunted House" };
        var incidence = new Incident("Lights failure");
        attraction.Incidents.Add(incidence);
        _repository.Add(attraction);
        _repository.Save();

        var stored = _repository.GetById(attraction.AttractionId);

        Assert.IsNotNull(stored);
        Assert.AreEqual("Haunted House", stored.Name);
        Assert.AreEqual(1, stored.Incidents.Count);
        Assert.AreEqual("Lights failure", stored.Incidents.First().Reason);
    }
}
