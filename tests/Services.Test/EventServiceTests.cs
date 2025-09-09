namespace Services.Test;

[TestClass]
public class EventServiceTests
{
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        var _eventService = new EventService();
        Assert.IsInstanceOfType<EventService>(_eventService);
    }
}
