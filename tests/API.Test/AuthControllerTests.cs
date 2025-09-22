using API.Controllers;
using DTOs.Request.Auth;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class AuthControllerTests
{
    private Mock<IUserService> _userServiceMock = null!;
    private Mock<ITokenService> _tokenServiceMock = null!;
    private AuthController _authController = null!;

    [TestInitialize]
    public void Setup()
    {
        _userServiceMock = new Mock<IUserService>();
        _tokenServiceMock = new Mock<ITokenService>();
        _authController = new AuthController(_userServiceMock.Object, _tokenServiceMock.Object);
    }

    [TestMethod]
    public void Login_ShouldCallServicesAndReturnOk()
    {
        var request = new LoginRequestDTO("test@mail.com", "password");
        var result = _authController.Login(request);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _userServiceMock.Verify(s => s.GetUserByEmailIfPasswordIsCorrect(request), Times.Once);
    }
}
