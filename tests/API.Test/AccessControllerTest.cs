using Moq;

namespace API.Test;

[TestClass]
public class AccessControllerTest
{
    private Mock<IAccessService> _mockAccessService = null!;
    private AccessController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockAccessService = new Mock<IAccessService>();
        _controller = new AccessController(_mockAccessService.Object);
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<AccessController>(_controller);
    }
}
