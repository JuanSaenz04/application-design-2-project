using API.Controllers;
using DTOs.Request.User;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class UsersControllerTest
{
    private UsersController _controller = null!;
    private Mock<IUserService> _userServiceMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _userServiceMock = new Mock<IUserService>();

        _controller = new UsersController(_userServiceMock.Object);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<UsersController>(_controller);
    }

    [TestMethod]
    public void GetUserSummariesList_ShouldCallServiceAndReturnOkObject()
    {
        var result = _controller.GetUserSummariesList();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _userServiceMock.Verify(s => s.GetUserSummariesList(), Times.Once);
    }

    [TestMethod]
    public void AddUserWithRoles_ShouldCallServiceAndReturnCreated()
    {
        var dto = new UserCreationDTO(
            FirstName: "Test",
            LastName: "User",
            Email: "test@mail.com",
            Password: "password",
            Roles: ["Operator"]);

        var result = _controller.AddUserWithRoles(dto);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result.Result);
        _userServiceMock.Verify(s => s.AddUserWithRoles(dto), Times.Once);
    }

    [TestMethod]
    public void SignupVisitor_ShouldCallServiceAndReturnCreated()
    {
        var dto = new VisitorSignupDTO(
            FirstName: "Test",
            LastName: "User",
            Email: "test@mail.com",
            Password: "password",
            BirthDate: DateTimeOffset.Now.AddYears(-20));

        var result = _controller.SignupVisitor(dto);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result.Result);
        _userServiceMock.Verify(s => s.SignupVisitor(dto), Times.Once);
    }

    [TestMethod]
    public void GetUserById_ShouldCallServiceAndReturnOkObject()
    {
        var userId = Guid.NewGuid();

        var result = _controller.GetUserById(userId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _userServiceMock.Verify(s => s.GetUserById(userId), Times.Once);
    }

    [TestMethod]
    public void UpdateUser_ShouldCallServiceAndReturnNoContent()
    {
        var userId = Guid.NewGuid();
        var dto = new UserModificationDTO(
            FirstName: "Updated",
            LastName: "User",
            Email: "updated@mail.com");

        var result = _controller.UpdateUser(userId, dto);

        Assert.IsInstanceOfType<NoContentResult>(result);
        _userServiceMock.Verify(s => s.UpdateUser(userId, dto), Times.Once);
    }
}
