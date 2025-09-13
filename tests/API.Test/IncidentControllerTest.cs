using API.Controllers;
using DTOs.Response.Incident;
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

    [TestMethod]
    public void GetIncidentById_ReturnsIncident()
    {
        var incidentId = Guid.NewGuid();
        var result = _controller.GetIncidentById(incidentId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockIncidentService.Verify(s => s.GetIncidentById(incidentId), Times.Once);
    }

    [TestMethod]
    public void UpdateIncident_CallsUpdateIncident()
    {
        var incidentId = Guid.NewGuid();
        var dto = new IncidentDto
        {
            IsActive = false
        };
        _controller.UpdateIncident(incidentId, dto);
        _mockIncidentService.Verify(s => s.UpdateIncident(incidentId, dto), Times.Once);
    }

    [TestMethod]
    public void DeleteIncident_CallsDeleteIncident()
    {
        var incidentId = Guid.NewGuid();
        _controller.DeleteIncident(incidentId, new IncidentDto());
        _mockIncidentService.Verify(s => s.DeleteIncident(incidentId), Times.Once);
    }
}