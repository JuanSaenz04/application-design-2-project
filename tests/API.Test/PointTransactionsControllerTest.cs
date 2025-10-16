using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class PointTransactionsControllerTest
{
    private Mock<IPointTransactionService> _pointTransactionServiceMock = null!;
    private Mock<ICurrentUserService> _currentUserServiceMock = null!;
    private PointTransactionController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _pointTransactionServiceMock = new Mock<IPointTransactionService>();
        _currentUserServiceMock = new Mock<ICurrentUserService>();
        _controller = new PointTransactionController(
            _pointTransactionServiceMock.Object,
            _currentUserServiceMock.Object);
    }

    [TestMethod]
    public void GetPointTransactions_ShouldReturnOkWithTransactions()
    {
        var userId = Guid.NewGuid();
        _currentUserServiceMock.Setup(s => s.GetCurrentUserId()).Returns(userId);

        var result = _controller.GetPointTransactions();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _pointTransactionServiceMock.Verify(s => s.GetTransactionsForUser(userId), Times.Once);
        _currentUserServiceMock.Verify(s => s.GetCurrentUserId(), Times.Once);
    }
}
