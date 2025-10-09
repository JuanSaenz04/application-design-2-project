using API.Controllers;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services.Interfaces;

namespace API.Test;

[TestClass]
public class RankingControllerTests
{
    private Mock<IRankingService> _rankingServiceMock = null!;
    private RankingController _rankingController = null!;

    [TestInitialize]
    public void Setup()
    {
        _rankingServiceMock = new Mock<IRankingService>();
        _rankingController = new RankingController(_rankingServiceMock.Object);
    }

    [TestMethod]
    public void GetTop10RankedVisitors_ShouldCallServiceAndReturnOk()
    {
        var result = _rankingController.GetTop10RankedVisitors();

        Assert.IsInstanceOfType<OkObjectResult>(result.Result);
        _rankingServiceMock.Verify(s => s.GetTop10RankedVisitors(), Times.Once);
    }
}
