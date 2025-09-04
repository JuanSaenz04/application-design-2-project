namespace Domain.Test;

[TestClass]
public class EventTest
{
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        var @event = new Event();
        Assert.IsInstanceOfType<Event>(@event);
    }
}
