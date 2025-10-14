using API.Controllers;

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
}
