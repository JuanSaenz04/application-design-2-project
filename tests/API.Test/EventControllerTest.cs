using API.Controllers;
using DTOs.Request.Attraction;
using DTOs.Request.Event;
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

        _mockEventService.Verify(s => s.GetEvents(), Times.Once);
    }

    [TestMethod]
    public void AddEvent_CallsAddEvent()
    {
        var dto = new EventCreationDTO
        {
            Name = "Admin",
            Date = DateTime.Today,
            Time = TimeSpan.Zero,
            Capacity = 100,
            AdditionalCost = 1000
        };

        var result = _controller.AddEvent(dto);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result.Result);
        _mockEventService.Verify(s => s.AddEvent(dto), Times.Once);
    }

    [TestMethod]
    public void GetEventById_ReturnsEventDetail()
    {
        var eventId = Guid.NewGuid();
        var result = _controller.GetEventById(eventId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _mockEventService.Verify(s => s.GetEventById(eventId), Times.Once);
    }

    [TestMethod]
    public void DeleteEvent_CallsDeleteEvent()
    {
        var eventId = Guid.NewGuid();

        var result = _controller.DeleteEvent(eventId);

        Assert.IsInstanceOfType<NoContentResult>(result);
        _mockEventService.Verify(s => s.DeleteEvent(eventId), Times.Once);
    }

    [TestMethod]
    public void GetAttractions_ReturnsListOfAttractions()
    {
        var eventId = Guid.NewGuid();

        var result = _controller.GetAttractions(eventId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockEventService.Verify(s => s.GetAttractions(eventId), Times.Once);
    }

    [TestMethod]
    public void AddAttraction_CallsAddAttraction()
    {
        var eventId = Guid.NewGuid();
        var dto = new AttractionIdDTO()
        {
            AttractionId = Guid.NewGuid()
        };

        var result = _controller.AddAttraction(eventId, dto);

        Assert.IsInstanceOfType<NoContentResult>(result);
        _mockEventService.Verify(s => s.AddAttraction(eventId, dto), Times.Once);
    }

    [TestMethod]
    public void DeleteAttraction_CallsDeleteAttraction()
    {
        var eventId = Guid.NewGuid();
        var attractionId = Guid.NewGuid();

        var result = _controller.DeleteAttraction(eventId, attractionId);

        Assert.IsInstanceOfType<NoContentResult>(result);
        _mockEventService.Verify(s => s.DeleteAttraction(eventId, attractionId), Times.Once);
    }
}
