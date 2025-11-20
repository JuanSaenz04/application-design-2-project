using API.Controllers;
using DTOs.Request.Reward;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class RewardControllerTest
{
    private Mock<IRewardService> _mockRewardsService = null!;
    private RewardController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockRewardsService = new Mock<IRewardService>();
        _controller = new RewardController(_mockRewardsService.Object);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<RewardController>(_controller);
    }

    [TestMethod]
    public void GetRewards_ReturnsListOfRewards()
    {
        var result = _controller.GetRewards();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);

        _mockRewardsService.Verify(s => s.GetRewards(), Times.Once);
    }

    [TestMethod]
    public void AddReward_CallsAddReward()
    {
        var dto = new RewardCreationDTO
        {
            Name = "Example",
            Description = "Example",
            Cost = 100,
            Quantity = 100,
            MembershipLevelRequired = "Premium"
        };

        var result = _controller.AddReward(dto);

        Assert.IsInstanceOfType<CreatedAtActionResult>(result.Result);
        _mockRewardsService.Verify(s => s.AddReward(dto), Times.Once);
    }

    [TestMethod]
    public void GetRewardById_ReturnsRewardDetail()
    {
        var rewardId = Guid.NewGuid();
        var result = _controller.GetRewardById(rewardId);

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _mockRewardsService.Verify(s => s.GetRewardById(rewardId), Times.Once);
    }
}
