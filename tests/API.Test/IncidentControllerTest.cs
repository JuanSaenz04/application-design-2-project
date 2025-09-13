using API.Controllers;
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
}