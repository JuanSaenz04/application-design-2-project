using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;

namespace DataAccess.Test;

[TestClass]
public class UserRepositoryTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private UserRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new UserRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    private static Administrator NewAdmin()
    {
        return new("Admin", "One", "admin1@mail.com", "password")
        {
        };
    }

    private static Operator NewOperator()
    {
        return new("Operator", "One", "operator1@mail.com", "password")
        {
        };
    }

    private static Visitor NewVisitor()
    {
        return new("Visitor", "One", "visitor1@mail.com", "password", new DateTime(1990, 1, 1))
        {
        };
    }

    [TestMethod]
    public void Add_ShouldAssignId()
    {
        var admin = NewAdmin();

        _repository.Add(admin);

        Assert.AreNotEqual(Guid.Empty, admin.UserId);
    }

    [TestMethod]
    public void Add_ShouldPersistUser()
    {
        var visitor = NewVisitor();

        _repository.Add(visitor);

        var stored = _repository.GetById(visitor.UserId);
        Assert.IsNotNull(stored);
        Assert.AreEqual(visitor.Email, stored!.Email);
    }

    [TestMethod]
    public void GetAll_WhenNoUsers_ShouldReturnEmpty()
    {
        var all = _repository.GetAll();

        Assert.AreEqual(0, all.Count());
    }

    [TestMethod]
    public void GetAll_WhenUsersExist_ShouldReturnAllUsers()
    {
        var a = NewAdmin();
        var o = NewOperator();
        var v = NewVisitor();
        _repository.Add(a);
        _repository.Add(o);
        _repository.Add(v);

        var all = _repository.GetAll();

        Assert.AreEqual(3, all.Count());
        Assert.AreEqual(1, all.Count(x => x is Administrator));
        Assert.AreEqual(1, all.Count(x => x is Operator));
        Assert.AreEqual(1, all.Count(x => x is Visitor));
    }

    [TestMethod]
    public void GetById_WhenExists_ShouldReturnUser()
    {
        var v = NewVisitor();
        _repository.Add(v);

        var found = _repository.GetById(v.UserId);

        Assert.IsNotNull(found);
        Assert.AreEqual(v.UserId, found!.UserId);
    }

    [TestMethod]
    public void GetById_WhenNotExists_ShouldReturnNull()
    {
        var missingId = Guid.NewGuid();

        var found = _repository.GetById(missingId);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void GetAdminById_WhenAdminExists_ShouldReturnAdmin()
    {
        var admin = NewAdmin();
        var visitor = NewVisitor();
        _repository.Add(admin);
        _repository.Add(visitor);

        var found = _repository.GetAdminById(admin.UserId);

        Assert.IsNotNull(found);
        Assert.IsInstanceOfType<Administrator>(found);
        Assert.AreEqual(admin.UserId, found!.UserId);
    }

    [TestMethod]
    public void GetAdminById_WhenIdBelongsToNonAdmin_ShouldReturnNull()
    {
        var op = NewOperator();
        _repository.Add(op);

        var found = _repository.GetAdminById(op.UserId);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void GetAdminById_WhenNotExists_ShouldReturnNull()
    {
        var missingId = Guid.NewGuid();

        var found = _repository.GetAdminById(missingId);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void GetOperatorById_WhenExists_ShouldReturnOperator()
    {
        var op = NewOperator();
        _repository.Add(op);

        var found = _repository.GetOperatorById(op.UserId);

        Assert.IsNotNull(found);
        Assert.IsInstanceOfType<Operator>(found);
        Assert.AreEqual(op.UserId, found!.UserId);
    }

    [TestMethod]
    public void GetOperatorById_WhenIdBelongsToOtherType_ShouldReturnNull()
    {
        var admin = NewAdmin();
        _repository.Add(admin);

        var found = _repository.GetOperatorById(admin.UserId);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void GetOperatorById_WhenNotExists_ShouldReturnNull()
    {
        var missingId = Guid.NewGuid();

        var found = _repository.GetOperatorById(missingId);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void GetVisitorById_WhenExists_ShouldReturnVisitor()
    {
        var v = NewVisitor();
        _repository.Add(v);

        var found = _repository.GetVisitorById(v.UserId);

        Assert.IsNotNull(found);
        Assert.IsInstanceOfType<Visitor>(found);
        Assert.AreEqual(v.UserId, found!.UserId);
    }

    [TestMethod]
    public void GetVisitorById_WhenIdBelongsToOtherType_ShouldReturnNull()
    {
        var op = NewOperator();
        _repository.Add(op);

        var found = _repository.GetVisitorById(op.UserId);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void GetVisitorById_WhenNotExists_ShouldReturnNull()
    {
        var missingId = Guid.NewGuid();

        var found = _repository.GetVisitorById(missingId);

        Assert.IsNull(found);
    }

    [TestMethod]
    public void Update_ShouldPersistModifiedValues()
    {
        var v = NewVisitor();
        _repository.Add(v);

        v.FirstName = "Updated";
        _repository.Update(v);

        var stored = _repository.GetById(v.UserId);
        Assert.IsNotNull(stored);
        Assert.AreEqual("Updated", stored.FirstName);
    }

    [TestMethod]
    public void Delete_WhenUserExists_ShouldRemoveAfterSave()
    {
        var v = NewVisitor();
        _repository.Add(v);

        _repository.Delete(v.UserId);
        _repository.Save();

        var found = _repository.GetById(v.UserId);
        Assert.IsNull(found);
        Assert.AreEqual(0, _repository.GetAll().Count());
    }

    [TestMethod]
    public void Delete_WhenUserDoesNotExist_ShouldNotAffectOthers()
    {
        var existing = NewVisitor();
        _repository.Add(existing);
        var missingId = Guid.NewGuid();

        _repository.Delete(missingId);
        _repository.Save();

        Assert.AreEqual(1, _repository.GetAll().Count());
        Assert.IsNotNull(_repository.GetById(existing.UserId));
    }

    [TestMethod]
    public void Save_ShouldPersistPendingChanges()
    {
        var admin = NewAdmin();
        _repository.Add(admin);

        _repository.Save();

        var found = _repository.GetById(admin.UserId);
        Assert.IsNotNull(found);
    }

    [TestMethod]
    public void CheckPassword_WhenCorrect_ShouldReturnTrue()
    {
        var v = NewVisitor();
        _repository.Add(v);

        var stored = _repository.GetById(v.UserId);
        Assert.IsNotNull(stored);
        Assert.IsTrue(stored!.CheckPassword("password"));
    }

    [TestMethod]
    public void CheckPassword_WhenIncorrect_ShouldReturnFalse()
    {
        var v = NewVisitor();
        _repository.Add(v);

        var stored = _repository.GetById(v.UserId);
        Assert.IsNotNull(stored);
        Assert.IsFalse(stored!.CheckPassword("wrongpassword"));
    }

    [TestMethod]
    public void ChangePassword_WhenOldPasswordCorrect_ShouldUpdatePassword()
    {
        var v = NewVisitor();
        _repository.Add(v);

        var stored = _repository.GetById(v.UserId);
        Assert.IsNotNull(stored);
        stored!.ChangePassword("password", "newpassword");
        _repository.Update(stored);
        _repository.Save();

        var updated = _repository.GetById(v.UserId);

        Assert.IsNotNull(updated);
        Assert.IsTrue(updated!.CheckPassword("newpassword"));
    }

    [TestMethod]
    public void GetAllAdmins_WhenAdminsExist_ShouldReturnAllAdmins()
    {
        var a1 = NewAdmin();
        var a2 = new Administrator("Admin", "Two", "admin2@mail.com", "password");

        _repository.Add(a1);
        _repository.Add(a2);

        var admins = _repository.GetAllAdmins();

        Assert.AreEqual(2, admins.Count());
        Assert.IsTrue(admins.Any(a => a.UserId == a1.UserId));
        Assert.IsTrue(admins.Any(a => a.UserId == a2.UserId));
    }

    [TestMethod]
    public void GetAllAdmins_WhenNoAdminsExist_ShouldReturnEmpty()
    {
        var o = NewOperator();
        var v = NewVisitor();

        _repository.Add(o);
        _repository.Add(v);

        var admins = _repository.GetAllAdmins();

        Assert.AreEqual(0, admins.Count());
    }
}
