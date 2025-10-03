using System.Security.Claims;
using API.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;

namespace API.Test.Filters;

[TestClass]
public class RoleAuthorizeAttributeTests
{
    private RoleAuthorizeAttribute _attribute = null!;

    [TestInitialize]
    public void Setup()
    {
        _attribute = new RoleAuthorizeAttribute();
    }

    [TestMethod]
    public void Constructor_ShouldInitializeInstance()
    {
        Assert.IsInstanceOfType<RoleAuthorizeAttribute>(_attribute);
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

        _attribute.OnAuthorization(authContext);

        Assert.IsNull(authContext.Result);
    }

    [TestMethod]
    public void OnAuthorization_WhenUserIsNotAuthenticated_ShouldReturnUnauthorized()
    {
        var httpContext = new DefaultHttpContext()
        {
            User = new ClaimsPrincipal()
        };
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

        _attribute.OnAuthorization(authContext);

        Assert.IsInstanceOfType<UnauthorizedResult>(authContext.Result);
    }

    [TestMethod]
    public void OnAuthorization_WhenUserLacksRequiredRole_ShouldReturnForbid()
    {
        var httpContext = new DefaultHttpContext();
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, "testuser"),
            new(ClaimTypes.Role, "Visitor")
        };
        var identity = new ClaimsIdentity(claims, "TestAuthType");
        httpContext.User = new ClaimsPrincipal(identity);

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

        _attribute.Roles = "Administrator";
        _attribute.OnAuthorization(authContext);

        Assert.IsInstanceOfType<StatusCodeResult>(authContext.Result);
        var statusCodeResult = (StatusCodeResult)authContext.Result!;
        Assert.AreEqual(StatusCodes.Status403Forbidden, statusCodeResult.StatusCode);
    }

    [TestMethod]
    public void OnAuthorization_WhenUserHasRequiredRole_ShouldNotReturnForbid()
    {
        var httpContext = new DefaultHttpContext();
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, "testuser"),
            new(ClaimTypes.Role, "Visitor"),
            new(ClaimTypes.Role, "Administrator")
        };

        var identity = new ClaimsIdentity(claims, "TestAuthType");
        httpContext.User = new ClaimsPrincipal(identity);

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

        _attribute.Roles = "Administrator";
        _attribute.OnAuthorization(authContext);

        Assert.IsNull(authContext.Result);
    }
}
