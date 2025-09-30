using API.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Services.Exceptions;

namespace API.Test.Middlewares;

[TestClass]
public class ExceptionHandlingMiddlewareTest
{
    private Mock<ILogger<ExceptionHandlingMiddleware>> _loggerMock = null!;

    [TestInitialize]
    public void Setup()
    {
        _loggerMock = new Mock<ILogger<ExceptionHandlingMiddleware>>();
    }

    [TestMethod]
    public async Task Invoke_WhenNextMiddlewareSucceeds_DoesNotModifyResponse()
    {
        RequestDelegate next = (context) =>
        {
            context.Response.StatusCode = StatusCodes.Status200OK;
            return Task.CompletedTask;
        };

        var middleware = new ExceptionHandlingMiddleware(next, _loggerMock.Object);
        var context = new DefaultHttpContext();

        await middleware.Invoke(context);

        Assert.AreEqual(StatusCodes.Status200OK, context.Response.StatusCode);

        _loggerMock.Verify(
            logger => logger.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Never);
    }

    [TestMethod]
    public async Task Invoke_WhenNextMiddlewareThrowsArgumentException_ReturnsInternalServerError()
    {
        var exceptionToThrow = new ArgumentException("Invalid argument");
        RequestDelegate next = (context) => throw exceptionToThrow;

        var middleware = new ExceptionHandlingMiddleware(next, _loggerMock.Object);

        var context = new DefaultHttpContext();

        await middleware.Invoke(context);

        Assert.AreEqual(StatusCodes.Status500InternalServerError, context.Response.StatusCode);

        _loggerMock.Verify(
            logger => logger.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [TestMethod]
    public async Task Invoke_WhenNextMiddlewareThrowsNotFoundException_ReturnsNotFound()
    {
        var exceptionToThrow = new Services.Exceptions.NotFoundException<string>("123");
        RequestDelegate next = (context) => throw exceptionToThrow;

        var middleware = new ExceptionHandlingMiddleware(next, _loggerMock.Object);

        var context = new DefaultHttpContext();

        await middleware.Invoke(context);

        Assert.AreEqual(StatusCodes.Status404NotFound, context.Response.StatusCode);

        _loggerMock.Verify(
            logger => logger.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Never);
    }

    [TestMethod]
    public async Task Invoke_WhenNextMiddlewareThrowsUniqueConstraintViolatedException_ReturnsConflict()
    {
        var exceptionToThrow = new Services.Exceptions.UniqueConstraintViolatedException<string>("Duplicate");
        RequestDelegate next = (context) => throw exceptionToThrow;

        var middleware = new ExceptionHandlingMiddleware(next, _loggerMock.Object);

        var context = new DefaultHttpContext();

        await middleware.Invoke(context);

        Assert.AreEqual(StatusCodes.Status409Conflict, context.Response.StatusCode);

        _loggerMock.Verify(
            logger => logger.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Never);
    }

    [TestMethod]
    public async Task Invoke_WhenNextMiddlewareThrowsAuthenticationException_ReturnsUnauthorized()
    {
        var exceptionToThrow = new AuthenticationException();
        RequestDelegate next = (context) => throw exceptionToThrow;

        var middleware = new ExceptionHandlingMiddleware(next, _loggerMock.Object);

        var context = new DefaultHttpContext();

        await middleware.Invoke(context);

        Assert.AreEqual(StatusCodes.Status401Unauthorized, context.Response.StatusCode);

        _loggerMock.Verify(
            logger => logger.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Never);
    }

    [TestMethod]
    public async Task Invoke_WhenNextMiddlewareThrowsGenericException_ReturnsInternalServerError()
    {
        var exceptionToThrow = new Exception("Something went wrong");
        RequestDelegate next = (context) => throw exceptionToThrow;

        var middleware = new ExceptionHandlingMiddleware(next, _loggerMock.Object);

        var context = new DefaultHttpContext();

        await middleware.Invoke(context);

        Assert.AreEqual(StatusCodes.Status500InternalServerError, context.Response.StatusCode);

        _loggerMock.Verify(
            logger => logger.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
