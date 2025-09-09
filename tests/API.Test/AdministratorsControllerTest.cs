using API.Controllers;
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
}
