using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Moq;
using Services.Exceptions;

namespace Services.Test;

[TestClass]
public class CurrentUserServiceTests
{
    private CurrentUserService _currentUserService = null!;
    private Mock<IHttpContextAccessor> _httpContextAccessorMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _currentUserService = new CurrentUserService(_httpContextAccessorMock.Object);
    }

    [TestMethod]
    public void Constructor_ShouldInitializeInstance()
    {
        Assert.IsInstanceOfType<CurrentUserService>(_currentUserService);
    }

    [TestMethod]
    public void GetCurrentUserId_WithValidUserIdClaim_ShouldReturnUserId()
    {
        var expectedUserId = Guid.NewGuid();
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, expectedUserId.ToString())
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext()
        {
            User = claimsPrincipal
        };
        _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(httpContext);

        var userId = _currentUserService.GetCurrentUserId();

        Assert.AreEqual(expectedUserId, userId);
    }

    [TestMethod]
    public void GetCurrentUserId_WithoutUserIdClaim_ShouldThrowAuthenticationException()
    {
        var claims = new List<Claim>();
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext()
        {
            User = claimsPrincipal
        };
        _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(httpContext);

        Assert.ThrowsException<AuthenticationException>(() => _currentUserService.GetCurrentUserId());
    }

    [TestMethod]
    public void GetCurrentUserId_WhenClaimIsInvalidGuid_ShouldThrowAuthenticationException()
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, "invalid-guid")
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext()
        {
            User = claimsPrincipal
        };
        _httpContextAccessorMock.Setup(a => a.HttpContext).Returns(httpContext);

        Assert.ThrowsException<AuthenticationException>(() => _currentUserService.GetCurrentUserId());
    }

    [TestMethod]
    public void GetCurrentUserId_WhenHttpContextIsNull_ShouldThrowAuthenticationException()
    {
        _httpContextAccessorMock.Setup(a => a.HttpContext).Returns((HttpContext?)null);

        Assert.ThrowsException<AuthenticationException>(() => _currentUserService.GetCurrentUserId());
    }
}
