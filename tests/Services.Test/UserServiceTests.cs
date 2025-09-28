using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;
using DTOs.Request.Auth;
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
        var roleRepository = new RoleRepository(_context);

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<UserProfile>();
            cfg.AddProfile<RoleProfile>();
        }, NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();

        _userService = new UserService(userRepository, roleRepository, mapper);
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
        // var dto1 = new UserCreationDTO
        // {
        //     FirstName = "Admin",
        //     LastName = "One",
        //     Email = "admin1@mail.com",
        //     Password = "password"
        // };
        // var dto2 = new UserCreationDTO
        // {
        //     FirstName = "Admin",
        //     LastName = "Two",
        //     Email = "admin2@mail.com",
        //     Password = "password"
        // };

        var dto1 = new UserCreationDTO(
            FirstName: "Admin",
            LastName: "One",
            Email: "admin1@mail.com",
            Password: "password",
            Roles: ["Administrator"]);

        var dto2 = new UserCreationDTO(
            FirstName: "Admin",
            LastName: "Two",
            Email: "admin2@mail.com",
            Password: "password",
            Roles: ["Administrator"]);

        _userService.AddUserWithRoles(dto1);
        _userService.AddUserWithRoles(dto2);
        var users = _userService.GetUserSummariesList();

        Assert.IsNotNull(users);
        Assert.AreEqual(2, users.Count());
        CollectionAssert.AreEquivalent(new List<string> { dto1.Email, dto2.Email }, users.Select(u => u.Email).ToList());
    }

    [TestMethod]
    public void AddAdministrator_ShouldAddUserAndReturnId()
    {
        var dto = new UserCreationDTO(
            FirstName: "Admin",
            LastName: "One",
            Email: "admin@mail.com",
            Password: "password",
            Roles: ["Administrator"]);

        var userId = _userService.AddUserWithRoles(dto);

        var user = _userService.GetUserById(userId);

        Assert.IsTrue(user.Roles.Any(r => r.Name == "Administrator"));
    }

    [TestMethod]
    public void AssignRoleToUser_ShouldAssignRole()
    {
        var dto = new UserCreationDTO(
            FirstName: "Admin",
            LastName: "One",
            Email: "mail@example.com",
            Password: "password",
            Roles: ["Administrator"]);

        var userId = _userService.AddUserWithRoles(dto);
        _userService.AssignRoleToUser(userId, "Operator");

        var user = _userService.GetUserById(userId);

        Assert.IsTrue(user.Roles.Any(r => r.Name == "Operator"));
    }

    [TestMethod]
    public void AssignRoleToUser_WhenUserDoesNotExist_ShouldThrowException()
    {
        var nonExistentUserId = Guid.NewGuid();
        Assert.ThrowsException<NotFoundException<User>>(() =>
        {
            _userService.AssignRoleToUser(nonExistentUserId, "Operator");
        });
    }

    [TestMethod]
    public void AssignRoleToUser_WhenUserAlreadyHasRole_ShouldNotDuplicateRole()
    {
        var dto = new UserCreationDTO(
            FirstName: "Admin",
            LastName: "One",
            Email: "admin@mail.com",
            Password: "password",
            Roles: ["Administrator"]);

        var userId = _userService.AddUserWithRoles(dto);
        _userService.AssignRoleToUser(userId, "Administrator");

        var user = _userService.GetUserById(userId);
        var adminRoles = user.Roles.Where(r => r.Name == "Administrator").ToList();

        Assert.AreEqual(1, adminRoles.Count);
    }

    [TestMethod]
    public void AddAdministrator_WhenEmailAlreadyExists_ShouldThrowException()
    {
        var dto1 = new UserCreationDTO(
            FirstName: "Admin",
            LastName: "One",
            Email: "admin@mail.com",
            Password: "password",
            Roles: ["Administrator"]);

        var dto2 = new UserCreationDTO(
            FirstName: "Admin",
            LastName: "Two",
            Email: "admin@mail.com",
            Password: "password",
            Roles: ["Administrator"]);

        _userService.AddUserWithRoles(dto1);
        Assert.ThrowsException<UniqueConstraintViolatedException<User>>(() =>
        {
            _userService.AddUserWithRoles(dto2);
        });
    }

    [TestMethod]
    public void GetUserById_ShouldReturnCorrectUser()
    {
        var dto = new UserCreationDTO(
            FirstName: "Admin",
            LastName: "One",
            Email: "mail@example.com",
            Password: "password",
            Roles: ["Administrator"]);

        var userId = _userService.AddUserWithRoles(dto);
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

    [TestMethod]
    public void SignupVisitor_ShouldAddVisitorAndReturnId()
    {
        var dto = new VisitorSignupDTO(
            FirstName: "Visitor",
            LastName: "One",
            Email: "visitor@mail.com",
            Password: "password",
            BirthDate: new DateTimeOffset(new DateTime(1990, 1, 1)));

        var userId = _userService.SignupVisitor(dto);

        var user = _userService.GetUserById(userId);
        Assert.IsNotNull(user);
        Assert.IsTrue(user.Roles.Any(r => r.Name == "Visitor"));
    }

    [TestMethod]
    public void SignupVisitor_WhenEmailAlreadyExists_ShouldThrowException()
    {
        var dto = new VisitorSignupDTO(
            FirstName: "Visitor",
            LastName: "One",
            Email: "mail@repeated.com",
            Password: "password",
            BirthDate: new DateTimeOffset(new DateTime(1990, 1, 1)));

        var dto2 = new VisitorSignupDTO(
            FirstName: "Visitor",
            LastName: "Two",
            Email: "mail@repeated.com",
            Password: "password",
            BirthDate: new DateTimeOffset(new DateTime(1992, 2, 2)));

        _userService.SignupVisitor(dto);

        Assert.ThrowsException<UniqueConstraintViolatedException<User>>(() =>
        {
            _userService.SignupVisitor(dto2);
        });
    }

    [TestMethod]
    public void SignupVisitor_ShouldSetMembershipLevelToStandard()
    {
        var dto = new VisitorSignupDTO(
            FirstName: "Visitor",
            LastName: "One",
            Email: "mail@test.com",
            Password: "password",
            BirthDate: new DateTimeOffset(new DateTime(1990, 1, 1)));

        var userId = _userService.SignupVisitor(dto);

        var user = _userService.GetUserById(userId);

        Assert.IsTrue(user.MembershipLevel == "Standard");
    }

    [TestMethod]
    public void AddUserWithRoles_WhenMultipleRoles_ShouldAssignAllRoles()
    {
        var dto = new UserCreationDTO(
            FirstName: "MultiRole",
            LastName: "User",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["Administrator", "Operator"]);

        var userId = _userService.AddUserWithRoles(dto);
        var user = _userService.GetUserById(userId);

        Assert.IsTrue(user.Roles.Any(r => r.Name == "Administrator"));
        Assert.IsTrue(user.Roles.Any(r => r.Name == "Operator"));
    }

    [TestMethod]
    public void AddUserWithRoles_WhenVisitorRoleWithoutBirthDate_ShouldThrowException()
    {
        var dto = new UserCreationDTO(
            FirstName: "Visitor",
            LastName: "NoBirthDate",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["Visitor", "Operator"]);

        Assert.ThrowsException<ArgumentException>(() =>
        {
            _userService.AddUserWithRoles(dto);
        });
    }

    [TestMethod]
    public void AddUserWithRoles_WhenVisitorRole_ShouldSetMembershipLevelIfNotProvided()
    {
        var dto = new UserCreationDTO(
            FirstName: "Visitor",
            LastName: "WithBirthDate",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["Visitor"],
            BirthDate: new DateTimeOffset(new DateTime(1995, 5, 5)));

        var userId = _userService.AddUserWithRoles(dto);
        var user = _userService.GetUserById(userId);

        Assert.IsTrue(user.MembershipLevel == "Standard");
    }

    [TestMethod]
    public void AddUserWithRoles_WhenInvalidRole_ShouldThrowException()
    {
        var dto = new UserCreationDTO(
            FirstName: "Invalid",
            LastName: "RoleUser",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["InvalidRole"]);

        Assert.ThrowsException<ArgumentException>(() =>
        {
            _userService.AddUserWithRoles(dto);
        });
    }

    [TestMethod]
    public void AddUserWithRoles_WhenInvalidMembershipLevel_ShouldThrowException()
    {
        var dto = new UserCreationDTO(
            FirstName: "Visitor",
            LastName: "WithInvalidMembership",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["Visitor"],
            BirthDate: new DateTimeOffset(new DateTime(1995, 5, 5)),
            MembershipType: "InvalidLevel");

        Assert.ThrowsException<ArgumentException>(() =>
        {
            _userService.AddUserWithRoles(dto);
        });
    }

    [TestMethod]
    public void AddUserWithRoles_WhenValidMembershipLevel_ShouldSetMembershipLevel()
    {
        var dto = new UserCreationDTO(
            FirstName: "Visitor",
            LastName: "WithValidMembership",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["Visitor"],
            BirthDate: new DateTimeOffset(new DateTime(1995, 5, 5)),
            MembershipType: "Premium");

        var userId = _userService.AddUserWithRoles(dto);
        var user = _userService.GetUserById(userId);

        Assert.IsTrue(user.MembershipLevel == "Premium");
    }

    [TestMethod]
    public void AddUserWithRoles_WhenBirthDaySet_ShouldSetBirthDate()
    {
        var birthDate = new DateTimeOffset(new DateTime(1990, 1, 1));
        var dto = new UserCreationDTO(
            FirstName: "User",
            LastName: "WithBirthDate",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["Visitor"],
            BirthDate: birthDate);

        var userId = _userService.AddUserWithRoles(dto);
        var user = _userService.GetUserById(userId);

        Assert.IsTrue(user.BirthDate == birthDate);
    }

    [TestMethod]
    public void GetUserByEmailIfPasswordIsCorrect_WhenCredentialsAreValid_ShouldReturnUser()
    {
        var dto = new UserCreationDTO(
            FirstName: "Admin",
            LastName: "One",
            Email: "admin@mail.com",
            Password: "password",
            Roles: ["Administrator"]);

        _userService.AddUserWithRoles(dto);
        var user = _userService.GetUserByEmailIfPasswordIsCorrect(new LoginRequestDTO("admin@mail.com", "password"));

        Assert.IsNotNull(user);
        Assert.AreEqual("admin@mail.com", user.Email);
    }

    [TestMethod]
    public void GetUserByEmailIfPasswordIsCorrect_WhenEmailDoesNotExist_ShouldThrowException()
    {
        Assert.ThrowsException<AuthenticationException>(() =>
        {
            _userService.GetUserByEmailIfPasswordIsCorrect(new LoginRequestDTO("non-existant@mail.com", "password"));
        });
    }

    [TestMethod]
    public void GetUserByEmailIfPasswordIsCorrect_WhenPasswordIsIncorrect_ShouldThrowException()
    {
        var dto = new UserCreationDTO(
            FirstName: "Admin",
            LastName: "One",
            Email: "admin@mail.com",
            Password: "password",
            Roles: ["Administrator"]);
        _userService.AddUserWithRoles(dto);

        Assert.ThrowsException<AuthenticationException>(() =>
        {
            _userService.GetUserByEmailIfPasswordIsCorrect(new LoginRequestDTO("admin@mail.com", "wrongpassword"));
        });
    }

    [TestMethod]
    public void AddUserWithRoles_WhenFirstUser_ShouldAlsoAssignAdministratorRole()
    {
        var dto = new VisitorSignupDTO(
            FirstName: "First",
            LastName: "User",
            Email: "test@mail.com",
            Password: "password",
            BirthDate: new DateTimeOffset(new DateTime(1995, 5, 5)));

        var userId = _userService.SignupVisitor(dto);

        var user = _userService.GetUserById(userId);

        Assert.IsTrue(user.Roles.Any(r => r.Name == "Administrator"));
    }

    [TestMethod]
    public void AddUserWithRoles_WhenNotFirstUser_ShouldNotAssignAdministratorRole()
    {
        var dto1 = new VisitorSignupDTO(
            FirstName: "First",
            LastName: "User",
            Email: "test@mail.com",
            Password: "password",
            BirthDate: new DateTimeOffset(new DateTime(1995, 5, 5)));

        var dto2 = new VisitorSignupDTO(
            FirstName: "Second",
            LastName: "User",
            Email: "test2@mail.com",
            Password: "password",
            BirthDate: new DateTimeOffset(new DateTime(1995, 5, 5)));

        _userService.SignupVisitor(dto1);
        var secondUserId = _userService.SignupVisitor(dto2);

        var secondUser = _userService.GetUserById(secondUserId);

        Assert.IsFalse(secondUser.Roles.Any(r => r.Name == "Administrator"));
    }

    [TestMethod]
    public void UpdateUser_WhenUserExists_ShouldUpdateUserDetails()
    {
        var dto = new UserCreationDTO(
            FirstName: "User",
            LastName: "One",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["Operator"]);

        var userId = _userService.AddUserWithRoles(dto);

        var modificationDto = new UserModificationDTO(
            FirstName: "Updated",
            LastName: "User",
            Email: "updated@mail.com");

        _userService.UpdateUser(userId, userId, modificationDto);

        var updatedUser = _userService.GetUserById(userId);

        Assert.AreEqual("Updated", updatedUser.FirstName);
        Assert.AreEqual("User", updatedUser.LastName);
        Assert.AreEqual("updated@mail.com", updatedUser.Email);
    }

    [TestMethod]
    public void UpdateUser_WhenUserDoesNotExist_ShouldThrowException()
    {
        var nonExistentUserId = Guid.NewGuid();

        var modificationDto = new UserModificationDTO(
            FirstName: "NonExistent",
            LastName: "User",
            Email: "nonexistent@mail.com");

        Assert.ThrowsException<NotFoundException<User>>(() =>
        {
            _userService.UpdateUser(nonExistentUserId, nonExistentUserId, modificationDto);
        });
    }

    [TestMethod]
    public void UpdateUser_WhenEmailAlreadyInUse_ShouldThrowException()
    {
        var dto1 = new UserCreationDTO(
            FirstName: "User",
            LastName: "One",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["Operator"]);

        var dto2 = new UserCreationDTO(
            FirstName: "User",
            LastName: "Two",
            Email: "test2@mail.com",
            Password: "password",
            Roles: ["Operator"]);

        var userId1 = _userService.AddUserWithRoles(dto1);
        _userService.AddUserWithRoles(dto2);

        var modificationDto = new UserModificationDTO(
            FirstName: "Updated",
            LastName: "User",
            Email: "test2@mail.com");

        Assert.ThrowsException<UniqueConstraintViolatedException<User>>(() =>
        {
            _userService.UpdateUser(userId1, userId1, modificationDto);
        });
    }

    [TestMethod]
    public void UpdateUser_WhenRequesterIsDifferent_ShouldThrowAuthorizationException()
    {
        var dto = new UserCreationDTO(
            FirstName: "User",
            LastName: "One",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["Operator"]);

        var userId = _userService.AddUserWithRoles(dto);
        var differentRequesterId = Guid.NewGuid();

        var modificationDto = new UserModificationDTO(
            FirstName: "Updated",
            LastName: "User",
            Email: "updated@mail.com");

        Assert.ThrowsException<AuthorizationException>(() =>
        {
            _userService.UpdateUser(userId, differentRequesterId, modificationDto);
        });
    }
}
