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
    public void SignupVisitor_ShouldAddVisitor()
    {
        _userService.SignupVisitor("Test", "User", "test@example.com", "password", new DateTime(1990, 1, 1));
        var users = _userService.GetUserSummariesList();

        Assert.AreEqual(1, users.Count());
        Assert.IsTrue(users.Any(u => u.Email == "test@example.com"));
    }

    [TestMethod]
    public void SignupVisitor_ShouldThrowException_WhenEmailAlreadyExists()
    {
        _userService.SignupVisitor("Test", "User", "test@example.com", "password", new DateTime(1990, 1, 1));

        Assert.ThrowsException<DuplicateEmailException>(() =>
        {
            _userService.SignupVisitor("Test2", "User2", "test@example.com", "another_password", new DateTime(1990, 1, 1));
        });
    }

    [TestMethod]
    public void GetAdministrators_WhenNoAdmins_ShouldReturnEmpty()
    {
        var admins = _userService.GetAdministrators();

        Assert.IsNotNull(admins);
        Assert.AreEqual(0, admins.Count());
    }

    [TestMethod]
    public void AddAdministrator_ShouldAddAdmin()
    {
        var dto = new UserCreationDTO
        {
            FirstName = "Admin",
            LastName = "One",
            Email = "admin@mail.com",
            Password = "password"
        };

        _userService.AddAdministrator(dto);
        var admins = _userService.GetAdministrators();

        Assert.AreEqual(1, admins.Count());
        Assert.IsTrue(admins.Any(a => a.Email == dto.Email));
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
    public void GetAdministrators_ReturnsAllAdministrators()
    {
        var admin = new UserCreationDTO
        {
            FirstName = "Admin",
            LastName = "One",
            Email = "admin1@mail.com",
            Password = "password"
        };

        var admin2 = new UserCreationDTO
        {
            FirstName = "Admin",
            LastName = "Two",
            Email = "admin2@mail.com",
            Password = "password"
        };

        _userService.AddAdministrator(admin);
        _userService.AddAdministrator(admin2);
        var admins = _userService.GetAdministrators();

        Assert.AreEqual(2, admins.Count());
        Assert.IsTrue(admins.Any(a => a.Email == admin.Email));
        Assert.IsTrue(admins.Any(a => a.Email == admin2.Email));
    }

    [TestMethod]
    public void GetAdministratorById_ShouldReturnAdmin_WhenExists()
    {
        var dto = new UserCreationDTO
        {
            FirstName = "Admin",
            LastName = "One",
            Email = "admin@mail.com",
            Password = "password"
        };

        var adminId = _userService.AddAdministrator(dto);

        var admin = _userService.GetAdministratorById(adminId);

        Assert.IsNotNull(admin);
        Assert.AreEqual(dto.Email, admin.Email);
    }

    [TestMethod]
    public void GetAdministratorById_WhenNotExists_ShouldThrowNotFoundException()
    {
        var nonExistentId = Guid.NewGuid();

        Assert.ThrowsException<NotFoundException<Administrator>>(() =>
        {
            _userService.GetAdministratorById(nonExistentId);
        });
    }
}
