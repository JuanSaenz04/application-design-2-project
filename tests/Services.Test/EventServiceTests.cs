namespace Services.Test;

[TestClass]
public class EventServiceTests
{
    private EventService _eventService = new EventService();

    [TestInitialize]
    public void Setup()
    {
        _eventService = new EventService();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<EventService>(_eventService);
    }

    [TestMethod]
    public void GetUserSummariesList_ShouldReturnEmptyList_WhenNoEvents()
    {
        var events = _eventService.GetEventSummariesList();

        Assert.IsNotNull(events);
        Assert.AreEqual(0, events.Count());
    }
}
