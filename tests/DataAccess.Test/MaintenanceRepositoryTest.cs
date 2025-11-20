using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;

namespace DataAccess.Test;

[TestClass]
public class MaintenanceRepositoryTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private MaintenanceRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new MaintenanceRepository(_context);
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
        var maintenance = new Maintenance();

        _repository.Add(maintenance);

        Assert.AreNotEqual(Guid.Empty, maintenance.Id);
    }

    [TestMethod]
    public void Add_ShouldPersistMaintenance()
    {
        var maintenance = new Maintenance { Description = "Preventive check" };

        _repository.Add(maintenance);
        _repository.Save();

        var loaded = _repository.GetById(maintenance.Id);
        Assert.IsNotNull(loaded);
        Assert.AreEqual("Preventive check", loaded.Description);
    }

    [TestMethod]
    public void Delete_ShouldRemoveMaintenance()
    {
        var maintenance = new Maintenance { Description = "deleted" };
        _repository.Add(maintenance);
        _repository.Save();

        var id = maintenance.Id;
        _repository.Delete(id);
        _repository.Save();

        var loaded = _repository.GetById(id);
        Assert.IsNull(loaded);
    }

    [TestMethod]
    public void GetAll_ShouldReturnAllMaintenances()
    {
        var maintenance1 = new Maintenance { Description = "First maintenance" };
        var maintenance2 = new Maintenance { Description = "Second maintenance" };
        _repository.Add(maintenance1);
        _repository.Add(maintenance2);
        _repository.Save();

        var result = _repository.GetAll();

        Assert.AreEqual(2, result.Count());
    }

    [TestMethod]
    public void GetAll_WithPredicate_ShouldReturnFilteredMaintenances()
    {
        var startDate = DateTimeOffset.UtcNow.AddDays(+1);
        var maintenance1 = new Maintenance { Description = "Active maintenance" };
        var maintenance2 = new Maintenance { Description = "Inactive maintenance", ScheduledStart = startDate };
        _repository.Add(maintenance1);
        _repository.Add(maintenance2);
        _repository.Save();

        var result = _repository.GetAll(m => m.ScheduledStart == startDate);

        Assert.AreEqual(1, result.Count());
        Assert.AreEqual("Inactive maintenance", result.First().Description);
    }

    [TestMethod]
    public void Update_ShouldModifyMaintenance()
    {
        var maintenance = new Maintenance { Description = "Original description" };
        _repository.Add(maintenance);
        _repository.Save();
        var id = maintenance.Id;

        maintenance.Description = "Updated description";
        _repository.Update(maintenance);
        _repository.Save();

        var loaded = _repository.GetById(id);
        Assert.IsNotNull(loaded);
        Assert.AreEqual("Updated description", loaded.Description);
    }
}
