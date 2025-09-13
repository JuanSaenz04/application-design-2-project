using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class IncidentControllerTest
{
    private Mock<IIncidentService> _mockIncidentService = null!;
    private IncidentController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockIncidentService = new Mock<IIncidentService>();
        _controller = new IncidentController(_mockIncidentService.Object);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<IncidentController>(_controller);
    }

    [TestMethod]
    public void GetIncidents_ReturnsListOfIncidents()
    {
        var result = _controller.GetIncidents();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockIncidentService.Verify(s => s.GetIncidents(), Times.Once);
    }
}