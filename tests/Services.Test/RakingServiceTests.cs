using AutoMapper;
using DataAccess.Interfaces;
using Domain;
using Moq;
using Services.Interfaces;

namespace Services.Test;

[TestClass]
public class RankingServiceTests
{
    private RankingService _rankingService = null!;

    [TestInitialize]
    public void Setup()
    {
        var mapperMock = new Mock<IMapper>();
        var userRepositoryMock = new Mock<IRepository<Visit>>();

        _rankingService = new RankingService(userRepositoryMock.Object, mapperMock.Object);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<RankingService>(_rankingService);
    }

    [TestMethod]
    public void GetTop10RankedVisitors_ShouldCallActiveStrategy()
    {
        var strategyMock = new Mock<IRankingStrategy>();
        _rankingService.ActiveStrategy = strategyMock.Object;

        var testDate = DateTimeOffset.Now.AddMonths(-1);

        _rankingService.GetTop10RankedVisitors(testDate);

        strategyMock.Verify(s => s.GetTop10RankedVisitors(testDate), Times.Once);
    }
}
