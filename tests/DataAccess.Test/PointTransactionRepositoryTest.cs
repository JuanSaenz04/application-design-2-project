using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;

namespace DataAccess.Test;

[TestClass]
public class PointTransactionRepositoryTest
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private PointTransactionRepository _repository = null!;
    private UserRepository _userRepository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new PointTransactionRepository(_context);
        _userRepository = new UserRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    private PointTransaction GetTestPointTransaction(int points = 100, string reason = "Test")
    {
        var user = _userRepository.GetAll(u => u.Email == "test@mail.com").FirstOrDefault();
        if (user is null)
        {
            user = new User("Test", "User", "test@mail.com", "password");
            _userRepository.Add(user);
            _userRepository.Save();
        }

        return new PointTransaction
        {
            UserId = user.UserId,
            Points = points,
            Timestamp = DateTimeOffset.Now,
            Reason = reason
        };
    }

    [TestMethod]
    public void Add_ShouldAssignId()
    {
        var transaction = GetTestPointTransaction();

        _repository.Add(transaction);

        Assert.AreNotEqual(Guid.Empty, transaction.PointTransactionId);
    }

    [TestMethod]
    public void Add_ShouldPersistTransaction()
    {
        var transaction = GetTestPointTransaction();

        _repository.Add(transaction);
        _repository.Save();

        var stored = _repository.GetById(transaction.PointTransactionId);
        Assert.IsNotNull(stored);
        Assert.AreEqual(transaction.Reason, stored.Reason);
    }

    [TestMethod]
    public void GetAll_WhenNoTransactions_ShouldReturnEmpty()
    {
        var all = _repository.GetAll();

        Assert.AreEqual(0, all.Count());
    }

    [TestMethod]
    public void GetAll_WhenTransactionsExist_ShouldReturnAll()
    {
        var t1 = GetTestPointTransaction(10, "A");
        var t2 = GetTestPointTransaction(20, "B");
        var t3 = GetTestPointTransaction(30, "C");
        _repository.Add(t1);
        _repository.Add(t2);
        _repository.Add(t3);
        _repository.Save();

        var all = _repository.GetAll();

        Assert.AreEqual(3, all.Count());
        Assert.IsTrue(all.Any(x => x.Reason == "A"));
        Assert.IsTrue(all.Any(x => x.Reason == "B"));
        Assert.IsTrue(all.Any(x => x.Reason == "C"));
    }

    [TestMethod]
    public void GetAll_WhenPredicate_ShouldReturnFiltered()
    {
        var t1 = GetTestPointTransaction(10);
        var t2 = GetTestPointTransaction(20);
        var t3 = GetTestPointTransaction(30);
        _repository.Add(t1);
        _repository.Add(t2);
        _repository.Add(t3);
        _repository.Save();

        var filtered = _repository.GetAll(t => t.Points >= 20);

        Assert.AreEqual(2, filtered.Count());
        Assert.IsTrue(filtered.All(t => t.Points >= 20));
    }

    [TestMethod]
    public void GetById_WhenExists_ShouldReturnTransaction()
    {
        var transaction = GetTestPointTransaction();
        _repository.Add(transaction);
        _repository.Save();

        var found = _repository.GetById(transaction.PointTransactionId);

        Assert.IsNotNull(found);
        Assert.AreEqual(transaction.PointTransactionId, found.PointTransactionId);
    }

    [TestMethod]
    public void GetById_WhenNotExists_ShouldReturnNull()
    {
        var found = _repository.GetById(Guid.NewGuid());

        Assert.IsNull(found);
    }

    [TestMethod]
    public void Update_ShouldPersistModifiedValues()
    {
        var transaction = GetTestPointTransaction();
        _repository.Add(transaction);
        _repository.Save();

        transaction.Reason = "Updated";
        _repository.Update(transaction);
        _repository.Save();

        var stored = _repository.GetById(transaction.PointTransactionId);
        Assert.IsNotNull(stored);
        Assert.AreEqual("Updated", stored.Reason);
    }

    [TestMethod]
    public void Delete_WhenExists_ShouldRemoveAfterSave()
    {
        var transaction = GetTestPointTransaction();
        _repository.Add(transaction);
        _repository.Save();

        _repository.Delete(transaction.PointTransactionId);
        _repository.Save();

        var found = _repository.GetById(transaction.PointTransactionId);
        Assert.IsNull(found);
    }
}
