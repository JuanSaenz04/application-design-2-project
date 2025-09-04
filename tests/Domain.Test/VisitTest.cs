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

    [TestMethod]
    public void EntryTime_Default_ReturnsTodaysDate()
    {
        Assert.AreEqual(DateTime.Today, _visit.EntryTime);
    }

    [TestMethod]
    public void EntryTimeSetter_ShouldModifyTheValue()
    {
        var newEntryTime = DateTime.Today.AddDays(1);
        _visit.EntryTime = newEntryTime;
        Assert.AreEqual(newEntryTime, _visit.EntryTime);
    }

    [TestMethod]
    public void ExitTime_Default_ReturnsTodaysDate()
    {
        Assert.AreEqual(DateTime.Today, _visit.ExitTime);
    }

    [TestMethod]
    public void ExitTimeSetter_ShouldModifyTheValue()
    {
        var newExitTime = DateTime.Today.AddDays(1);
        _visit.ExitTime = newExitTime;
        Assert.AreEqual(newExitTime, _visit.ExitTime);
    }

    [TestMethod]
    public void AttractionVisitedSetter_ShouldSetTheAttractionVisited()
    {
        Attraction attraction = new Attraction();

        _visit.AttractionVisited = attraction;

        Assert.AreEqual(attraction, _visit.AttractionVisited);
    }
}
