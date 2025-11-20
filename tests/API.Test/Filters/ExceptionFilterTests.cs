using System.Net;
using API.Filters;
using Domain;
using DTOs.Response.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services.Exceptions;

namespace API.Test.Filters;

[TestClass]
public class ExceptionFilterTests
{
    private ExceptionContext _context;
    private readonly ExceptionFilter _attribute;

    public ExceptionFilterTests()
    {
        _context = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            []);
        _attribute = new ExceptionFilter(NullLogger<ExceptionFilter>.Instance);
    }

    [TestInitialize]
    public void Initialize()
    {
        _context = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            []);
    }

    [TestMethod]
    public void OnException_WhenExceptionIsNotRegistered_ShouldResponseInternalError()
    {
        _context.Exception = new Exception("Not registered");
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;

        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.InternalServerError, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual("Internal server error", dto.Message);
    }

    [TestMethod]
    public void OnException_WhenNotFoundException_ShouldResponseNotFound()
    {
        _context.Exception = new NotFoundException<Event>(1);
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;

        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.NotFound, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual(_context.Exception.Message, dto.Message);
    }

    [TestMethod]
    public void OnException_WhenConflictException_ShouldResponseConflict()
    {
        _context.Exception = new EventCapacityExceededException();
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;

        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.Conflict, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual(_context.Exception.Message, dto.Message);
    }

    [TestMethod]
    public void OnException_WhenAuthenticationException_ShouldResponseUnauthorized()
    {
        _context.Exception = new AuthenticationException();
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;

        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.Unauthorized, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual(_context.Exception.Message, dto.Message);
    }

    [TestMethod]
    public void OnException_WhenAuthorizationException_ShouldResponseForbidden()
    {
        _context.Exception = new AuthorizationException("message");
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;

        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.Forbidden, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual(_context.Exception.Message, dto.Message);
    }

    [TestMethod]
    public void OnException_WhenAttractionAccessDeniedException_ShouldResponseForbidden()
    {
        _context.Exception = new AttractionAccessDeniedException();
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;

        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.Forbidden, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual(_context.Exception.Message, dto.Message);
    }

    [TestMethod]
    public void OnException_WhenInvalidStrategyNameException_ShouldResponseBadRequest()
    {
        _context.Exception = new InvalidStrategyNameException("Invalid strategy name");
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;

        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual(_context.Exception.Message, dto.Message);
    }

    [TestMethod]
    public void OnException_WhenInvalidRoleException_ShouldResponseBadRequest()
    {
        _context.Exception = new InvalidRoleException("InvalidRole", ["Visitor", "Operator", "Admin"]);
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;

        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual(_context.Exception.Message, dto.Message);
    }

    [TestMethod]
    public void OnException_WhenMissingBirthDateException_ShouldResponseBadRequest()
    {
        _context.Exception = new MissingBirthDateException();
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;

        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual(_context.Exception.Message, dto.Message);
    }

    [TestMethod]
    public void OnException_WhenInvalidMembershipLevelException_ShouldResponseBadRequest()
    {
        _context.Exception = new InvalidMembershipLevelException("InvalidMembershipLevel");
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual(_context.Exception.Message, dto.Message);
    }

    [TestMethod]
    public void OnException_WhenInvalidMaintenanceDateException_ShouldResponseBadRequest()
    {
        _context.Exception = new InvalidMaintenanceDateException();
        _attribute.OnException(_context);

        var response = _context.Result as ObjectResult;
        Assert.IsNotNull(response);
        Assert.AreEqual((int)HttpStatusCode.BadRequest, response.StatusCode);

        var dto = response.Value as ExceptionFilterResponseDTO;
        Assert.IsNotNull(dto);
        Assert.IsFalse(dto.ExecutionSuccessful);
        Assert.AreEqual(_context.Exception.Message, dto.Message);
    }

    [TestMethod]
    public void OnException_WhenLoggerIsSetAndErrorIs500_ShouldLogResponses()
    {
        var context = new ExceptionContext(
            new ActionContext(
                new Mock<HttpContext>().Object,
                new RouteData(),
                new ActionDescriptor()),
            [])
        {
            Exception = new Exception("Not registered")
        };
        var loggerMock = new Mock<ILogger<ExceptionFilter>>();

        var attributeWithLogger = new ExceptionFilter(loggerMock.Object);

        attributeWithLogger.OnException(context);

        loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("An unhandled exception occurred.")),
                context.Exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
