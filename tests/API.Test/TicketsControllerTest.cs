using API.Controllers;

namespace API.Test;

[TestClass]
public class TicketControllerTest
{
    private TicketsController _controller = null!;

    [TestInitialize]
    public void Setup()
    {
        _controller = new TicketsController();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<TicketsController>(_controller);
    }
}
