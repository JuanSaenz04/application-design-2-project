using API.Controllers;
using DTOs.Request.Attraction;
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
    public void GetAttractions_ReturnsUnauthorized()
    {
        _mockAttractionService.Setup(s => s.GetAttractionSummaries()).Throws(new UnauthorizedAccessException());
        var result = _controller.GetAttractions();
        Assert.IsInstanceOfType<UnauthorizedResult>(result.Result);
    }

    [TestMethod]
    public void GetAttractions_ReturnsForbidden()
    {
        _mockAttractionService.Setup(s => s.GetAttractionSummaries()).Throws(new System.Security.SecurityException());
        var result = _controller.GetAttractions();
        Assert.IsInstanceOfType<ForbidResult>(result.Result);
    }

    [TestMethod]
    public void GetAttractions_ReturnsInternalServerError()
    {
        _mockAttractionService.Setup(s => s.GetAttractionSummaries()).Throws(new Exception());
        var result = _controller.GetAttractions();
        Assert.IsInstanceOfType<ObjectResult>(result.Result);
        var objectResult = result.Result as ObjectResult;
        Assert.AreEqual(500, objectResult?.StatusCode);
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
    public void GetAttractionById_ReturnsUnauthorized()
    {
        var attractionId = Guid.NewGuid();
        _mockAttractionService.Setup(s => s.GetAttractionById(attractionId)).Throws(new UnauthorizedAccessException());
        var result = _controller.GetAttractionById(attractionId);
        Assert.IsInstanceOfType<UnauthorizedResult>(result.Result);
    }

    [TestMethod]
    public void GetAttractionById_ReturnsForbidden()
    {
        var attractionId = Guid.NewGuid();
        _mockAttractionService.Setup(s => s.GetAttractionById(attractionId)).Throws(new System.Security.SecurityException());
        var result = _controller.GetAttractionById(attractionId);
        Assert.IsInstanceOfType<ForbidResult>(result.Result);
    }

    [TestMethod]
    public void GetAttractionById_ReturnsNotFound()
    {
        var attractionId = Guid.NewGuid();
        _mockAttractionService.Setup(s => s.GetAttractionById(attractionId)).Returns((DTOs.Response.Attraction.AttractionDetailDto)null!);
        var result = _controller.GetAttractionById(attractionId);
        Assert.IsInstanceOfType<NotFoundResult>(result.Result);
    }

    [TestMethod]
    public void GetAttractionById_ReturnsInternalServerError()
    {
        var attractionId = Guid.NewGuid();
        _mockAttractionService.Setup(s => s.GetAttractionById(attractionId)).Throws(new Exception());
        var result = _controller.GetAttractionById(attractionId);
        Assert.IsInstanceOfType<ObjectResult>(result.Result);
        var objectResult = result.Result as ObjectResult;
        Assert.AreEqual(500, objectResult?.StatusCode);
    }

    [TestMethod]
    public void AddAttraction_ReturnsUnauthorized()
    {
        var creationDto = new AttractionCreationDto
        {
            Name = "Montaña Rusa",
            Description = "alta velocidad",
            Capacity = 120,
            MinimumAge = 24,
            Type = "Show"
        };
        _mockAttractionService.Setup(s => s.AddAttraction(creationDto)).Throws(new UnauthorizedAccessException());
        var result = _controller.AddAttraction(creationDto);
        Assert.IsInstanceOfType<UnauthorizedResult>(result);
    }

    [TestMethod]
    public void AddAttraction_ReturnsForbidden()
    {
        var creationDto = new AttractionCreationDto
        {
            Name = "Montaña Rusa",
            Description = "alta velocidad",
            Capacity = 120,
            MinimumAge = 24,
            Type = "Show"
        };
        _mockAttractionService.Setup(s => s.AddAttraction(creationDto)).Throws(new System.Security.SecurityException());
        var result = _controller.AddAttraction(creationDto);
        Assert.IsInstanceOfType<ForbidResult>(result);
    }

    [TestMethod]
    public void AddAttraction_ReturnsInternalServerError()
    {
        var creationDto = new AttractionCreationDto
        {
            Name = "Montaña Rusa",
            Description = "alta velocidad",
            Capacity = 120,
            MinimumAge = 24,
            Type = "Show"
        };
        _mockAttractionService.Setup(s => s.AddAttraction(creationDto)).Throws(new Exception());
        var result = _controller.AddAttraction(creationDto);
        Assert.IsInstanceOfType<ObjectResult>(result);
        var objectResult = result as ObjectResult;
        Assert.AreEqual(500, objectResult?.StatusCode);
    }
}
