using API.Controllers;
using DTOs.Request.Maintenance;
using DTOs.Response.Maintenance;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class MaintenanceControllerTest
{
    private Mock<IMaintenanceService> _mockMaintenanceService = null!;
    private MaintenanceController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockMaintenanceService = new Mock<IMaintenanceService>();
        _controller = new MaintenanceController(_mockMaintenanceService.Object);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<MaintenanceController>(_controller);
    }

    [TestMethod]
    public void GetAllMaintenances_CallsGetAllMaintenances()
    {
        var result = _controller.GetAllMaintenances();

        Assert.IsInstanceOfType<OkObjectResult>(result);
        _mockMaintenanceService.Verify(s => s.GetAllMaintenances(), Times.Once);
    }

    [TestMethod]
    public void GetMaintenanceById_CallsGetMaintenanceById()
    {
        var maintenanceId = Guid.NewGuid();

        var result = _controller.GetMaintenanceById(maintenanceId);

        Assert.IsInstanceOfType<OkObjectResult>(result);
        _mockMaintenanceService.Verify(s => s.GetMaintenanceById(maintenanceId), Times.Once);
    }

    [TestMethod]
    public void ScheduleMaintenance_CallsScheduleMaintenance()
    {
        var dto = new MaintenanceCreationDto
        {
            AttractionId = Guid.NewGuid(),
            ScheduledStart = DateTimeOffset.UtcNow.AddDays(1),
            EstimatedDuration = TimeSpan.FromHours(2),
            Description = "Test maintenance"
        };

        var result = _controller.ScheduleMaintenance(dto);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result);
        _mockMaintenanceService.Verify(s => s.ScheduleMaintenance(dto), Times.Once);
    }

    [TestMethod]
    public void IsAttractionUnderMaintenance_CallsService()
    {
        var attractionId = Guid.NewGuid();
        _mockMaintenanceService
            .Setup(s => s.IsAttractionUnderMaintenance(attractionId))
            .Returns(new MaintenanceStatusDto() { AttractionId = attractionId, IsUnderMaintenance = true });
        var result = _controller.IsAttractionUnderMaintenance(attractionId);

        Assert.IsInstanceOfType<OkObjectResult>(result);
        _mockMaintenanceService.Verify(s => s.IsAttractionUnderMaintenance(attractionId), Times.Once);
    }
}
