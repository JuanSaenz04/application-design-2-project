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

    [TestMethod]
    public void Add_ShouldPersistUser()
    {
        var newUser = new User("Juani", "Perez", "juani@test.com", "password123");

        _repository.Add(newUser);
        _repository.Save();

        var retrievedUser = _repository.GetAll().FirstOrDefault(u => u.Email == "juani@test.com");
        Assert.IsNotNull(retrievedUser);
        Assert.AreEqual("Juani", retrievedUser.FirstName);
    }

    [TestMethod]
    public void Add_DuplicateEmail_ShouldThrowException()
    {
        var user1 = new User("User", "One", "user@mail.com", "pass");
        var user2 = new User("User", "Two", "user@mail.com", "pass");
        _repository.Add(user1);
        _repository.Add(user2);
        Assert.ThrowsException<Microsoft.EntityFrameworkCore.DbUpdateException>(_repository.Save);
    }

    [TestMethod]
    public void Add_ShouldAssignId()
    {
        var newUser = new User("Jane", "Doe", "user@mail.com", "password");
        Assert.AreEqual(Guid.Empty, newUser.UserId);

        _repository.Add(newUser);
        _repository.Save();

        Assert.AreNotEqual(Guid.Empty, newUser.UserId);
    }

    [TestMethod]
    public void GetAll_WhenNoUsers_ShouldReturnEmpty()
    {
        var users = _repository.GetAll();

        Assert.IsNotNull(users);
        Assert.IsFalse(users.Any());
    }

    [TestMethod]
    public void GetAll_WithMultipleUsers_ShouldReturnAll()
    {
        var user1 = new User("User", "One", "user1@test.com", "pass");
        var user2 = new User("User", "Two", "user2@test.com", "pass");
        _repository.Add(user1);
        _repository.Add(user2);
        _repository.Save();

        var users = _repository.GetAll();

        Assert.AreEqual(2, users.Count());
    }

    [TestMethod]
    public void GetById_WithExistingUser_ShouldReturnUser()
    {
        var userToAdd = new User("Test", "User", "findme@test.com", "pass");
        _repository.Add(userToAdd);
        _repository.Save();

        var foundUser = _repository.GetById(userToAdd.UserId);

        Assert.IsNotNull(foundUser);
        Assert.AreEqual(userToAdd.Email, foundUser.Email);
    }

    [TestMethod]
    public void GetById_WithNonExistentUser_ShouldReturnNull()
    {
        var nonExistentId = Guid.NewGuid();

        var foundUser = _repository.GetById(nonExistentId);

        Assert.IsNull(foundUser);
    }

    [TestMethod]
    public void Update_ShouldModifyExistingUser()
    {
        var originalUser = new User("Original", "Name", "update@test.com", "pass");
        _repository.Add(originalUser);
        _repository.Save();

        originalUser.FirstName = "Updated";
        _repository.Update(originalUser);

        var userFromDb = _repository.GetById(originalUser.UserId);
        Assert.IsNotNull(userFromDb);
        Assert.AreEqual("Updated", userFromDb.FirstName);
    }

    [TestMethod]
    public void Delete_WithExistingUser_ShouldRemoveUser()
    {
        var userToDelete = new User("Delete", "Me", "deleteme@test.com", "pass");
        _repository.Add(userToDelete);
        _repository.Save();

        _repository.Delete(userToDelete.UserId);
        _repository.Save();

        var userFromDb = _repository.GetById(userToDelete.UserId);
        Assert.IsNull(userFromDb);
    }

    [TestMethod]
    public void Delete_WithNonExistentUser_ShouldNotThrowException()
    {
        var nonExistentId = Guid.NewGuid();

        _repository.Delete(nonExistentId);
    }

    [TestMethod]
    public void GetAll_WithPredicate_ShouldReturnFilteredUsers()
    {
        var user1 = new User("User1", "Test", "test1@mail.com", "pass");
        var user2 = new User("User2", "Test", "test2@mail.com", "pass");
        _repository.Add(user1);
        _repository.Add(user2);
        _repository.Save();

        var filteredUsers = _repository.GetAll(u => u.Email.StartsWith("test1"));

        Assert.AreEqual(1, filteredUsers.Count());
        Assert.IsTrue(filteredUsers.All(u => u.Email.StartsWith("test1")));
    }
}
