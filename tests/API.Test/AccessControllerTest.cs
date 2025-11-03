using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace API.Test;

[TestClass]
public class AccessControllerTest
{
    private Mock<IAccessService> _mockAccessService = null!;
    private AccessController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockAccessService = new Mock<IAccessService>();
        _controller = new AccessController(_mockAccessService.Object);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<AccessController>(_controller);
    }

    [TestMethod]
    public void Create_CallsEnterAttraction()
    {
        var dto = new VisitCreationDto
        {
            AttractionId = Guid.NewGuid(),
            TicketId = Guid.NewGuid()
        };

        var result = _controller.Create(dto);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result);
        _mockAccessService.Verify(s => s.EnterAttraction(dto.AttractionId, dto.TicketId), Times.Once);
    }

    [TestMethod]
    public void Exit_CallsExitAttraction()
    {
        var ticketId = Guid.NewGuid();

        var result = _controller.Exit(ticketId);

        Assert.IsInstanceOfType<NoContentResult>(result);
        _mockAccessService.Verify(s => s.ExitAttraction(ticketId), Times.Once);
    }

    [TestMethod]
    public void GetVisitsBetweenDates_CallsGetVisitsBetweenDates()
    {
        var attractionId = Guid.NewGuid();
        var startDate = DateTimeOffset.UtcNow.AddDays(-7);
        var endDate = DateTimeOffset.UtcNow;

        var result = _controller.GetAllAttractionsVisitsBetweenDates(startDate, endDate);
        Assert.IsInstanceOfType<OkObjectResult>(result);

        _mockAccessService.Verify(s => s.GetAllAttractionsVisitsBetweenDates(startDate, endDate), Times.Once);
    }

    [TestMethod]
    public void GetAllAttractionsVisitsBetweenDates_CallsGetAllAttractionsVisitsBetweenDates()
    {
        var startDate = DateTimeOffset.UtcNow.AddDays(-7);
        var endDate = DateTimeOffset.UtcNow;

        var result = _controller.GetAllAttractionsVisitsBetweenDates(startDate, endDate);
        Assert.IsInstanceOfType<OkObjectResult>(result);

        _mockAccessService.Verify(s => s.GetAllAttractionsVisitsBetweenDates(startDate, endDate), Times.Once);
    }

    [TestMethod]
    public void GetAllVisits_CallsGetAllVisits()
    {
        var result = _controller.GetAllUnexitedVisits();
        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockAccessService.Verify(s => s.GetAllUnexitedVisits(), Times.Once);
    }
}
