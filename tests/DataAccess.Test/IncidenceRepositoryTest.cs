using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;

namespace DataAccess.Test;

[TestClass]
public class IncidenceRepositoryTest
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IncidenceRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new IncidenceRepository(_context);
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
        var incidence = new Incidence("Test Reason");

        _repository.Add(incidence);

        Assert.AreNotEqual(Guid.Empty, incidence.Id);
    }

    [TestMethod]
    public void Add_ShouldPersistIncidence()
    {
        var incidence = new Incidence("Test Reason");

        _repository.Add(incidence);

        var stored = _repository.GetById(incidence.Id);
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
        var a = new Incidence("A");
        var b = new Incidence("B");
        var c = new Incidence("C");
        _repository.Add(a);
        _repository.Add(b);
        _repository.Add(c);

        var all = _repository.GetAll();

        Assert.AreEqual(3, all.Count());
        Assert.AreEqual(1, all.Count(x => x.Reason is "A"));
        Assert.AreEqual(1, all.Count(x => x.Reason is "B"));
        Assert.AreEqual(1, all.Count(x => x.Reason is "C"));
    }

    [TestMethod]
    public void GetById_WhenExists_ShouldReturnIncidences()
    {
        var incidence = new Incidence("Test Reason");
        _repository.Add(incidence);

        var found = _repository.GetById(incidence.Id);

        Assert.IsNotNull(found);
        Assert.AreEqual(incidence.Id, found.Id);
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
        var a = new Incidence("Initial");
        _repository.Add(a);

        a.Reason = "Updated";
        _repository.Update(a);

        var stored = _repository.GetById(a.Id);
        Assert.IsNotNull(stored);
        Assert.AreEqual("Updated", stored.Reason);
    }

    [TestMethod]
    public void Delete_WhenIncidenceExists_ShouldRemoveAfterSave()
    {
        var incidence = new Incidence("To be deleted");
        _repository.Add(incidence);

        _repository.Delete(incidence.Id);
        _repository.Save();

        var found = _repository.GetById(incidence.Id);
        Assert.IsNull(found);
        Assert.AreEqual(0, _repository.GetAll().Count());
    }

    [TestMethod]
    public void Delete_WhenIncidenceDoesNotExist_ShouldNotAffectOthers()
    {
        var existing = new Incidence("Existing");
        _repository.Add(existing);
        var missingId = Guid.NewGuid();

        _repository.Delete(missingId);
        _repository.Save();

        Assert.AreEqual(1, _repository.GetAll().Count());
        Assert.IsNotNull(_repository.GetById(existing.Id));
    }

    [TestMethod]
    public void Save_ShouldPersistPendingChanges()
    {
        var a = new Incidence("Pending");
        _repository.Add(a);

        _repository.Save();

        var found = _repository.GetById(a.Id);
        Assert.IsNotNull(found);
    }
}
