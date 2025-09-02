namespace Domain.Test;

[TestClass]
public class AttractionTests
{
    private Attraction _attraction = new Attraction();

    [TestInitialize]
    public void SetUp()
    {
        _attraction = new Attraction();
    }
    
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Attraction>(_attraction);
    }
}