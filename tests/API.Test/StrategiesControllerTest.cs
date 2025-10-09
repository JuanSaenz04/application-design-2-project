using API.Controllers;
using DTOs.Request.Ranking;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;
using Services.RankingStrategies;

namespace API.Test;

[TestClass]
public class StrategiesControllerTest
{
    private Mock<IRankingService> _rankingServiceMock = null!;
    private Mock<IRankingStrategyProvider> _strategyProviderMock = null!;
    private Mock<IRankingStrategyRegistry> _strategyRegistryMock = null!;
    private StrategiesController _strategiesController = null!;

    [TestInitialize]
    public void Setup()
    {
        _rankingServiceMock = new Mock<IRankingService>();
        _strategyProviderMock = new Mock<IRankingStrategyProvider>();
        _strategyRegistryMock = new Mock<IRankingStrategyRegistry>();
        _strategiesController = new StrategiesController(
            _strategyProviderMock.Object,
            _strategyRegistryMock.Object,
            _rankingServiceMock.Object);
    }

    [TestMethod]
    public void SetRankingStrategy_ShouldReturnOk()
    {
        var dto = new SetRankingStrategyDTO("PointsPerAttraction");

        var result = _strategiesController.SetRankingStrategy(dto);

        Assert.IsInstanceOfType<NoContentResult>(result);
        _rankingServiceMock.Verify(s => s.SetRankingStrategy(dto.StrategyName), Times.Once);
    }

    [TestMethod]
    public void GetAvailableStrategies_ShouldReturnOk()
    {
        _strategyProviderMock.Setup(s => s.GetActiveStrategy()).Returns(new PointsPerAttractionStrategy());
        var result = _strategiesController.GetAvailableStrategies();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _strategyProviderMock.Verify(s => s.GetActiveStrategy(), Times.Once);
        _strategyRegistryMock.Verify(s => s.GetAllStrategyNames(), Times.Once);
    }
}
