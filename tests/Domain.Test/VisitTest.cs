namespace Domain.Test;

[TestClass]
public class VisitTest
{
    private Visit _visit = new();

    [TestInitialize]
    public void Setup()
    {
        _visit = new();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<Visit>(_visit);
    }
}
