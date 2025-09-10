using API.Controllers;
using DTOs.Request.Time;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class TimeControllerTest
{
    private Mock<ITimeService> _mockTimeService = null!;
    private TimeController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockTimeService = new Mock<ITimeService>();
        _controller = new TimeController(_mockTimeService.Object);
    }

    [TestMethod]
    public void GetCurrentTime_ReturnsFormattedTime()
    {
        _mockTimeService.Setup(s => s.CurrentTime)
            .Returns(new DateTimeOffset(2024, 10, 27, 15, 30, 0, TimeSpan.Zero));

        var result = _controller.GetCurrentTime();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockTimeService.Verify(s => s.CurrentTime, Times.Once);
    }

    [TestMethod]
    public void SetCustomTime_CallsSetCurrentTime()
    {
        var request = new SetTimeRequest
        {
            TimeValue = new DateTimeOffset(2023, 10, 27, 10, 0, 0, TimeSpan.FromHours(-3))
        };

        var result = _controller.SetCustomTime(request);

        Assert.IsInstanceOfType<NoContentResult>(result);

        _mockTimeService.Verify(s => s.SetCurrentTime(request.TimeValue), Times.Once);
    }
}
