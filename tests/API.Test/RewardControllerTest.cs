using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;

namespace API.Test;

[TestClass]
public class RewardControllerTest
{
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        var _controller = new RewardController();
        Assert.IsInstanceOfType<RewardController>(_controller);
    }

    [TestMethod]
    public void GetRewards_ReturnsListOfRewards()
    {
        var _controller = new RewardController();
        var _mockRewardsService = new Mock<RewardService>();
        var result = _controller.GetRewards();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockRewardsService.Verify(s => s.GetRewards(), Times.Once);
    }
}
