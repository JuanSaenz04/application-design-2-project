namespace Services.Test;

[TestClass]
public class TicketServiceTest
{
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        var _ticketService = new TicketService();
        Assert.IsInstanceOfType<TicketService>(_ticketService);
    }
}
