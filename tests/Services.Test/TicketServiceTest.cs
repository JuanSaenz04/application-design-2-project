namespace Services.Test;

[TestClass]
public class TicketServiceTest
{
    private TicketService _ticketService = null!;

    [TestInitialize]
    public void Setup()
    {
        _ticketService = new TicketService();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<TicketService>(_ticketService);
    }
}
