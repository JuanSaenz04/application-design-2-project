using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;
using DTOs.Request.User;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Exceptions;
using Services.Interfaces;
using Services.Mapping;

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

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<UserProfile>();
        }, NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();

        _userService = new UserService(userRepository, mapper);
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
    public void GetUserSummariesList_WhenUsersExist_ShouldReturnAllUsers()
    {
        var dto1 = new UserCreationDTO
        {
            FirstName = "Admin",
            LastName = "One",
            Email = "admin1@mail.com",
            Password = "password"
        };
        var dto2 = new UserCreationDTO
        {
            FirstName = "Admin",
            LastName = "Two",
            Email = "admin2@mail.com",
            Password = "password"
        };

        _userService.AddAdministrator(dto1);
        _userService.AddAdministrator(dto2);
        var users = _userService.GetUserSummariesList();

        Assert.IsNotNull(users);
        Assert.AreEqual(2, users.Count());
        CollectionAssert.AreEquivalent(new List<string> { dto1.Email, dto2.Email }, users.Select(u => u.Email).ToList());
    }

    [TestMethod]
    public void AddAdministrator_WhenEmailAlreadyExists_ShouldThrowException()
    {
        var dto = new UserCreationDTO
        {
            FirstName = "Admin",
            LastName = "One",
            Email = "admin@mail.com",
            Password = "password"
        };

        var dto2 = new UserCreationDTO
        {
            FirstName = "Admin",
            LastName = "Two",
            Email = "admin2@mail.com",
            Password = "password"
        };

        _userService.AddAdministrator(dto);
        Assert.ThrowsException<DuplicateEmailException>(() =>
        {
            _userService.AddAdministrator(dto);
        });
    }

    [TestMethod]
    public void GetUserById_ShouldReturnCorrectUser()
    {
        var dto = new UserCreationDTO
        {
            FirstName = "Admin",
            LastName = "One",
            Email = "mail@example.com",
            Password = "password"
        };

        var userId = _userService.AddAdministrator(dto);
        var user = _userService.GetUserById(userId);

        Assert.IsNotNull(user);
        Assert.AreEqual("mail@example.com", user.Email);
    }

    [TestMethod]
    public void GetUserById_WhenUserDoesNotExist_ShouldThrowException()
    {
        var nonExistentUserId = Guid.NewGuid();
        Assert.ThrowsException<NotFoundException<User>>(() =>
        {
            _userService.GetUserById(nonExistentUserId);
        });
    }
}
