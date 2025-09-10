using API.Controllers;
using DTOs.Request.User;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class AdministratorsControllerTest
{
    private Mock<IUserService> _mockUserService = null!;
    private AdministratorsController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockUserService = new Mock<IUserService>();
        _controller = new AdministratorsController(_mockUserService.Object);
    }

    [TestMethod]
    public void GetAdministrators_ReturnsListOfAdmins()
    {
        var result = _controller.GetAdministrators();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockUserService.Verify(s => s.GetAdministrators(), Times.Once);
    }

    [TestMethod]
    public void AddAdministrator_CallsAddAdministrator()
    {
        var dto = new UserCreationDTO
        {
            FirstName = "Admin",
            LastName = "User",
            Email = "admin@mail.com",
            Password = "password"
        };

        var result = _controller.AddAdministrator(dto);

        Assert.IsInstanceOfType<CreatedResult>(result);
        _mockUserService.Verify(s => s.AddAdministrator(dto), Times.Once);
    }

    [TestMethod]
    public void GetAdministratorById_ReturnsAdminDetail()
    {
        var adminId = Guid.NewGuid();
        var result = _controller.GetAdministratorById(adminId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _mockUserService.Verify(s => s.GetAdministratorById(adminId), Times.Once);
    }
}
