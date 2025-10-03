using System.Security.Claims;
using API.Filters;
using DTOs.Response.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Services;
using Services.Interfaces;

namespace API.Test.Filters;

[TestClass]
public class JwtAuthenticationFilterTests
{
    private const string TestSecretKey = "SUPER_LONG_SECRET_KEY_FOR_TESTING_PURPOSES_12345678901234567890123456789";
    private const string TestIssuer = "https://test.issuer.com";
    private const string TestAudience = "https://test.audience.com";

    private static IConfiguration _configuration = null!;
    private static JwtAuthenticationFilter _filter = null!;
    private static ITokenService _tokenService = null!; // Used as a helper to generate tokens

    [TestInitialize]
    public void Setup()
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "Jwt:Key", TestSecretKey },
            { "Jwt:Issuer", TestIssuer },
            { "Jwt:Audience", TestAudience }
        };

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        _tokenService = new TokenService(_configuration);
        _filter = new JwtAuthenticationFilter(_configuration);
    }

    [TestMethod]
    public void Constructor_ShouldInitializeInstance()
    {
        Assert.IsInstanceOfType<JwtAuthenticationFilter>(_filter);
    }

    [TestMethod]
    public void OnAuthorization_WhenAllowAnonymousAttributePresent_ShouldSkipValidation()
    {
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext
        {
            HttpContext = httpContext,
            RouteData = new RouteData(),
            ActionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor
            {
                EndpointMetadata = [new AllowAnonymousAttribute()]
            }
        };
        var authContext = new AuthorizationFilterContext(actionContext, [])
        {
            HttpContext = httpContext
        };

        _filter.OnAuthorization(authContext);

        Assert.IsFalse(httpContext.User.Identity?.IsAuthenticated ?? false);
        Assert.IsFalse(httpContext.User.Claims.Any());
    }

    [TestMethod]
    public void OnAuthorization_WhenNoTokenProvided_ShouldSkipValidation()
    {
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext
        {
            HttpContext = httpContext,
            RouteData = new RouteData(),
            ActionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor()
        };
        var authContext = new AuthorizationFilterContext(actionContext, [])
        {
            HttpContext = httpContext
        };

        _filter.OnAuthorization(authContext);

        Assert.IsFalse(httpContext.User.Identity?.IsAuthenticated ?? false);
        Assert.IsFalse(httpContext.User.Claims.Any());
    }

    [TestMethod]
    public void OnAuthorization_WhenInvalidTokenProvided_ShouldSkipValidation()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Authorization = new StringValues("Bearer INVALID_TOKEN");
        var actionContext = new ActionContext
        {
            HttpContext = httpContext,
            RouteData = new RouteData(),
            ActionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor()
        };

        var authContext = new AuthorizationFilterContext(actionContext, [])
        {
            HttpContext = httpContext
        };

        _filter.OnAuthorization(authContext);

        Assert.IsFalse(httpContext.User.Identity?.IsAuthenticated ?? false);
        Assert.IsFalse(httpContext.User.Claims.Any());
    }

    [TestMethod]
    public void OnAuthorization_WhenValidTokenProvided_ShouldAuthenticateUser()
    {
        var userId = Guid.NewGuid();
        var user = new UserDetailDTO(
            FirstName: "Test",
            LastName: "User",
            Email: "test@mail.com",
            UserId: userId,
            Roles: [new(Guid.NewGuid(), "Admin"), new(Guid.NewGuid(), "User")]);

        var token = _tokenService.GenerateToken(user);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Authorization = new StringValues($"Bearer {token}");
        var actionContext = new ActionContext
        {
            HttpContext = httpContext,
            RouteData = new RouteData(),
            ActionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor()
        };

        var authContext = new AuthorizationFilterContext(actionContext, [])
        {
            HttpContext = httpContext
        };

        _filter.OnAuthorization(authContext);

        Assert.IsTrue(httpContext.User.Identity?.IsAuthenticated ?? false);
        Assert.AreEqual(userId.ToString(), httpContext.User?.FindFirstValue(ClaimTypes.NameIdentifier));
        var roles = httpContext.User?.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
        CollectionAssert.AreEquivalent(new List<string> { "Admin", "User" }, roles);
    }

    [TestMethod]
    public void OnAuthorization_WhenKeyIsNull_ShouldThrowException()
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "Jwt:Issuer", TestIssuer },
            { "Jwt:Audience", TestAudience }
        };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        var filter = new JwtAuthenticationFilter(config);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Authorization = new StringValues("Bearer SOME_TOKEN");
        var actionContext = new ActionContext
        {
            HttpContext = httpContext,
            RouteData = new RouteData(),
            ActionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor()
        };

        var authContext = new AuthorizationFilterContext(actionContext, [])
        {
            HttpContext = httpContext
        };

        var ex = Assert.ThrowsException<Exception>(() => filter.OnAuthorization(authContext));
        Assert.AreEqual("JWT Key is not configured.", ex.Message);
    }

    [TestMethod]
    public void OnAuthorization_WhenIssuerIsNull_ShouldThrowException()
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "Jwt:Key", TestSecretKey },
            { "Jwt:Audience", TestAudience }
        };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        var filter = new JwtAuthenticationFilter(config);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Authorization = new StringValues("Bearer SOME_TOKEN");
        var actionContext = new ActionContext
        {
            HttpContext = httpContext,
            RouteData = new RouteData(),
            ActionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor()
        };

        var authContext = new AuthorizationFilterContext(actionContext, [])
        {
            HttpContext = httpContext
        };

        var ex = Assert.ThrowsException<Exception>(() => filter.OnAuthorization(authContext));
        Assert.AreEqual("JWT Issuer is not configured.", ex.Message);
    }

    [TestMethod]
    public void OnAuthorization_WhenAudienceIsNull_ShouldThrowException()
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "Jwt:Key", TestSecretKey },
            { "Jwt:Issuer", TestIssuer }
        };

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        var filter = new JwtAuthenticationFilter(config);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers.Authorization = new StringValues("Bearer SOME_TOKEN");
        var actionContext = new ActionContext
        {
            HttpContext = httpContext,
            RouteData = new RouteData(),
            ActionDescriptor = new Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor()
        };

        var authContext = new AuthorizationFilterContext(actionContext, [])
        {
            HttpContext = httpContext
        };

        var ex = Assert.ThrowsException<Exception>(() => filter.OnAuthorization(authContext));
        Assert.AreEqual("JWT Audience is not configured.", ex.Message);
    }
}
