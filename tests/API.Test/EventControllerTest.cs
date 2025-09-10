using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class EventControllerTest
{
    private Mock<IEventService> _mockEventService = null!;
    private EventsController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockEventService = new Mock<IEventService>();
        _controller = new EventsController(_mockEventService.Object);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<EventsController>(_controller);
    }

    [TestMethod]
    public void GetEvents_ReturnsListOfEvents()
    {
        var result = _controller.GetEvents();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockEventService.Verify(s => s.GetEventSummariesList(), Times.Once);
    }
}
