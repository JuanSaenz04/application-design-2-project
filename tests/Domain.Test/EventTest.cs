namespace Domain.Test;

[TestClass]
public class EventTest
{
    private Event _event = new();

    [TestInitialize]
    public void Setup()
    {
        _event = new();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Event>(_event);
    }

    [TestMethod]
    public void Name_Default_ReturnsEmptyString()
    {
        Assert.AreEqual(string.Empty, _event.Name);
    }
}
