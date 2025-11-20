using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;

namespace DataAccess.Test;

[TestClass]
public class IncidentRepositoryTest
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IncidentRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new IncidentRepository(_context);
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
        var incidence = new Incident("Test Reason");

        _repository.Add(incidence);

        Assert.AreNotEqual(Guid.Empty, incidence.IncidentId);
    }

    [TestMethod]
    public void Add_ShouldPersistIncidence()
    {
        var incidence = new Incident("Test Reason");

        _repository.Add(incidence);

        var stored = _repository.GetById(incidence.IncidentId);
        Assert.IsNotNull(stored);
        Assert.AreEqual(incidence.Reason, stored.Reason);
    }

    [TestMethod]
    public void GetAll_WhenNoIncidences_ShouldReturnEmpty()
    {
        var all = _repository.GetAll();

        Assert.AreEqual(0, all.Count());
    }

    [TestMethod]
    public void GetAll_WhenIncidenceExist_ShouldReturnAllIncidences()
    {
        var a = new Incident("A");
        var b = new Incident("B");
        var c = new Incident("C");
        _repository.Add(a);
        _repository.Add(b);
        _repository.Add(c);
        _repository.Save();

        var all = _repository.GetAll();

        Assert.AreEqual(3, all.Count());
        Assert.AreEqual(1, all.Count(x => x.Reason is "A"));
        Assert.AreEqual(1, all.Count(x => x.Reason is "B"));
        Assert.AreEqual(1, all.Count(x => x.Reason is "C"));
    }

    [TestMethod]
    public void GetAll_WhenPredicate_ShouldReturnFilteredIncidences()
    {
        var a = new Incident("A") { IsActive = true };
        var b = new Incident("B") { IsActive = true };
        var c = new Incident("C") { IsActive = false };
        _repository.Add(a);
        _repository.Add(b);
        _repository.Add(c);
        _repository.Save();

        var filtered = _repository.GetAll(i => i.IsActive == true);
        Assert.AreEqual(2, filtered.Count());
        Assert.IsTrue(filtered.All(i => i.IsActive == true));
    }

    [TestMethod]
    public void GetById_WhenExists_ShouldReturnIncidences()
    {
        var incidence = new Incident("Test Reason");
        _repository.Add(incidence);

        var found = _repository.GetById(incidence.IncidentId);

        Assert.IsNotNull(found);
        Assert.AreEqual(incidence.IncidentId, found.IncidentId);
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
        var a = new Incident("Initial");
        _repository.Add(a);
        _repository.Save();

        a.Reason = "Updated";
        _repository.Update(a);
        _repository.Save();

        var stored = _repository.GetById(a.IncidentId);
        Assert.IsNotNull(stored);
        Assert.AreEqual("Updated", stored.Reason);
    }

    [TestMethod]
    public void Delete_WhenIncidenceExists_ShouldRemoveAfterSave()
    {
        var incidence = new Incident("To be deleted");
        _repository.Add(incidence);
        _repository.Save();

        _repository.Delete(incidence.IncidentId);
        _repository.Save();

        var found = _repository.GetById(incidence.IncidentId);
        Assert.IsNull(found);
        Assert.AreEqual(0, _repository.GetAll().Count());
    }

    [TestMethod]
    public void Delete_WhenIncidenceDoesNotExist_ShouldNotAffectOthers()
    {
        var existing = new Incident("Existing");
        _repository.Add(existing);
        var missingId = Guid.NewGuid();

        _repository.Delete(missingId);
        _repository.Save();

        Assert.AreEqual(1, _repository.GetAll().Count());
        Assert.IsNotNull(_repository.GetById(existing.IncidentId));
    }

    [TestMethod]
    public void Save_ShouldPersistPendingChanges()
    {
        var a = new Incident("Pending");
        _repository.Add(a);

        _repository.Save();

        var found = _repository.GetById(a.IncidentId);
        Assert.IsNotNull(found);
    }
}
