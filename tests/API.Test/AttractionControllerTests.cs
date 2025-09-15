using API.Controllers;
using DTOs.Request.Attraction;
using DTOs.Response.Attraction;
using DTOs.Response.Incident;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class AttractionControllerTests
{
    private Mock<IAttractionService> _mockAttractionService = null!;
    private AttractionController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockAttractionService = new Mock<IAttractionService>();
        _controller = new AttractionController(_mockAttractionService.Object);
    }

    [TestMethod]
    public void GetAttractions_ReturnsListOfAttractions()
    {
        var result = _controller.GetAttractions();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockAttractionService.Verify(s => s.GetAttractionSummaries(), Times.Once);
    }

    [TestMethod]
    public void AddAttraction_ReturnsCreated()
    {
        var creationDto = new AttractionCreationDto
        {
            Name = "Montaña Rusa",
            Description = "alta velocidad",
            Capacity = 120,
            MinimumAge = 24,
            Type = "Show"
        };
        var result = _controller.AddAttraction(creationDto);
        Assert.IsInstanceOfType(result, typeof(CreatedResult));
        _mockAttractionService.Verify(s => s.AddAttraction(creationDto), Times.Once);
    }

    [TestMethod]
    public void GetAttractionById_ReturnsAttractionDetail()
    {
        var attractionId = Guid.NewGuid();
        var result = _controller.GetAttractionById(attractionId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _mockAttractionService.Verify(s => s.GetAttractionById(attractionId), Times.Once);
    }

    [TestMethod]
    public void UpdateAttraction_ReturnsUpdated()
    {
        var modifiedDto = new AttractionCreationDto
        {
            Name = "Piratas",
            Description = "Peligroso",
            Capacity = 100,
            MinimumAge = 21,
            Type = "Simulator"
        };

        var attractionId = Guid.NewGuid();
        _mockAttractionService.Setup(s => s.GetAttractionById(attractionId)).Returns(new AttractionDetailDto
        {
            Name = "Montaña Rusa",
            Description = "alta velocidad",
            Capacity = 120,
            MinimumAge = 24,
            Type = "Show"
        });
        var result = _controller.UpdateAttraction(attractionId, modifiedDto);
        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockAttractionService.Verify(s => s.UpdateAttraction(attractionId, modifiedDto), Times.Once);
    }

    [TestMethod]
    public void DeleteAttraction_ReturnsNoContent()
    {
        var attractionId = Guid.NewGuid();

        var result = _controller.DeleteAttraction(attractionId);

        Assert.IsInstanceOfType(result, typeof(NoContentResult));
        _mockAttractionService.Verify(s => s.DeleteAttraction(attractionId), Times.Once);
    }

    [TestMethod]
    public void GetAttractionIncidents_ReturnsIncidents()
    {
        var attractionId = Guid.NewGuid();
        var result = _controller.GetIncidentsOfAttraction(attractionId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockAttractionService.Verify(s => s.GetIncidentsOfAttraction(attractionId), Times.Once);
    }

    [TestMethod]
    public void AddIncidentToAttraction_DelegatesCorrectly()
    {
        var attractionId = Guid.NewGuid();
        var incidentDto = new IncidentDto() { Reason = "test", IsActive = true };
        var result = _controller.AddIncidentToAttraction(attractionId, incidentDto);
        Assert.IsInstanceOfType(typeof(CreatedResult), result.CreatedAtActionResult);
        _mockAttractionService.Verify(s=> s.AddIncidentToAttraction(attractionId, incidentDto), Times.Once);
    }
}
