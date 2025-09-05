using DataAccess;
using DataAccess.Repositories;
using DataAccess.Test.Helpers;
using Services.Interfaces;

namespace Services.Test;

[TestClass]
public class UserServiceTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IUserService _userService = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        var userRepository = new UserRepository(_context);
        _userService = new UserService(userRepository);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<UserService>(_userService);
    }

    [TestMethod]
    public void GetUserSummariesList_ShouldReturnEmptyList_WhenNoUsers()
    {
        var users = _userService.GetUserSummariesList();

        Assert.IsNotNull(users);
        Assert.AreEqual(0, users.Count());
    }

    [TestMethod]
    public void SignupVisitor_ShouldAddVisitor()
    {
        _userService.SignupVisitor("Test", "User", "test@example.com", "password", new DateTime(1990, 1, 1));
        var users = _userService.GetUserSummariesList();

        Assert.AreEqual(1, users.Count());
    }

    [TestMethod]
    public void SignupVisitor_ShouldThrowException_WhenEmailAlreadyExists()
    {
        _userService.SignupVisitor("Test", "User", "test@example.com", "password", new DateTime(1990, 1, 1));

        Assert.ThrowsException<Services.Exceptions.DuplicateEmailException>(() =>
        {
            _userService.SignupVisitor("Test2", "User2", "test@example.com", "another_password", new DateTime(1990, 1, 1));
        });
    }
}