using API.Controllers;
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
}
