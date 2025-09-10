using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class EventControllerTest
{
    private Mock<IEventService> _mockEventsService = null!;
    private EventsController _controller = null!;

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        _mockEventsService = new Mock<IEventService>();
        _controller = new EventsController(_mockEventsService.Object);
        Assert.IsInstanceOfType<EventsController>(_controller);
    }
}
