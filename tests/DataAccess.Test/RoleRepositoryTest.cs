using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;

[TestClass]
public class RoleRepositoryTest
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private RoleRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new RoleRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void Add_ShouldPersistRole()
    {
        var newRole = new Role("Admin");

        _repository.Add(newRole);
        _repository.Save();

        var retrievedRole = _repository.GetAll(r => r.Name == "Admin").FirstOrDefault();
        Assert.IsNotNull(retrievedRole);
        Assert.AreEqual("Admin", retrievedRole.Name);
    }

    [TestMethod]
    public void GetAll_WhenNoRoles_ShouldReturnEmpty()
    {
        var roles = _repository.GetAll();

        Assert.IsNotNull(roles);
        Assert.IsFalse(roles.Any());
    }

    [TestMethod]
    public void GetAll_WithMultipleRoles_ShouldReturnAll()
    {
        _repository.Add(new Role("Admin"));
        _repository.Add(new Role("Visitor"));
        _repository.Save();

        var roles = _repository.GetAll();

        Assert.AreEqual(2, roles.Count());
    }

    [TestMethod]
    public void GetAll_WithPredicate_ShouldReturnFilteredRoles()
    {
        _repository.Add(new Role("Admin"));
        _repository.Add(new Role("Visitor"));
        _repository.Add(new Role("Operator"));
        _repository.Save();

        var admins = _repository.GetAll(r => r.Name == "Admin");

        Assert.AreEqual(1, admins.Count());
        Assert.AreEqual("Admin", admins.First().Name);
    }

    [TestMethod]
    public void GetById_WithExistingRole_ShouldReturnRole()
    {
        var roleToAdd = new Role("Moderator");
        _repository.Add(roleToAdd);
        _repository.Save();
        var addedRole = _repository.GetAll(r => r.Name == "Moderator").First();

        var foundRole = _repository.GetById(addedRole.RoleId);

        Assert.IsNotNull(foundRole);
        Assert.AreEqual(addedRole.RoleId, foundRole.RoleId);
    }

    [TestMethod]
    public void GetById_WithNonExistentRole_ShouldReturnNull()
    {
        var nonExistentId = Guid.NewGuid();

        var foundRole = _repository.GetById(nonExistentId);

        Assert.IsNull(foundRole);
    }

    [TestMethod]
    public void Update_ShouldModifyExistingRole()
    {
        var originalRole = new Role("OldName");
        _repository.Add(originalRole);
        _repository.Save();
        var roleToUpdate = _repository.GetAll(r => r.Name == "OldName").First();

        roleToUpdate.Name = "NewName";
        _repository.Update(roleToUpdate);
        _repository.Save();

        var roleFromDb = _repository.GetById(roleToUpdate.RoleId);
        Assert.IsNotNull(roleFromDb);
        Assert.AreEqual("NewName", roleFromDb.Name);
    }

    [TestMethod]
    public void Delete_WithExistingRole_ShouldRemoveRole()
    {
        var roleToDelete = new Role("Temporary");
        _repository.Add(roleToDelete);
        _repository.Save();
        var addedRole = _repository.GetAll(r => r.Name == "Temporary").First();

        _repository.Delete(addedRole.RoleId);
        _repository.Save();

        var roleFromDb = _repository.GetById(addedRole.RoleId);
        Assert.IsNull(roleFromDb);
    }
}
