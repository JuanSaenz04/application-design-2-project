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
    public void AddAttraction_ReturnsCreatedResult()
    {
        var creationDto = new AttractionCreationDto
        {
            Name = "Montaña Rusa",
            Description = "Atracción de alta velocidad",
            Capacity = 120,
            MinimumAge = 24,
            Type = "Show"
        };
        var result = _controller.AddAttraction(creationDto);

        Assert.IsInstanceOfType<CreatedResult>(result);
        _mockAttractionService.Verify(s => s.AddAttraction(creationDto), Times.Once);
    }
}
