using API.Controllers;
using DTOs.Request.Ranking;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;
using Services.RankingStrategies;

namespace API.Test;

[TestClass]
public class RankingControllerTests
{
    private Mock<IRankingService> _rankingServiceMock = null!;
    private Mock<IRankingStrategyProvider> _strategyProviderMock = null!;
    private Mock<IRankingStrategyRegistry> _strategyRegistryMock = null!;
    private RankingController _rankingController = null!;

    [TestInitialize]
    public void Setup()
    {
        _rankingServiceMock = new Mock<IRankingService>();
        _strategyProviderMock = new Mock<IRankingStrategyProvider>();
        _strategyRegistryMock = new Mock<IRankingStrategyRegistry>();
        _rankingController = new RankingController(
            _rankingServiceMock.Object,
            _strategyProviderMock.Object,
            _strategyRegistryMock.Object);
    }

    [TestMethod]
    public void GetTop10RankedVisitors_ShouldCallServiceAndReturnOk()
    {
        var result = _rankingController.GetTop10RankedVisitors();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _rankingServiceMock.Verify(s => s.GetTop10RankedVisitors(), Times.Once);
    }

    [TestMethod]
    public void SetRankingStrategy_ShouldReturnOk()
    {
        var dto = new SetRankingStrategyDTO("PointsPerAttraction");

        var result = _rankingController.SetRankingStrategy(dto);

        Assert.IsInstanceOfType<NoContentResult>(result);
        _rankingServiceMock.Verify(s => s.SetRankingStrategy(dto.StrategyName), Times.Once);
    }

    [TestMethod]
    public void GetAvailableStrategies_ShouldReturnOk()
    {
        _strategyProviderMock.Setup(s => s.GetActiveStrategy()).Returns(new PointsPerAttractionStrategy());
        var result = _rankingController.GetAvailableStrategies();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _strategyProviderMock.Verify(s => s.GetActiveStrategy(), Times.Once);
        _strategyRegistryMock.Verify(s => s.GetAllStrategyNames(), Times.Once);
    }
}
