namespace Domain.Test;
[TestClass]
public class AttractionTests
{
    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        var attraction = new Attraction();
        
        Assert.IsInstanceOfType<Attraction>(attraction);
    }
}