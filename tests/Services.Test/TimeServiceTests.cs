using Microsoft.Extensions.Time.Testing;
using Services.Interfaces;

namespace Services.Test;

[TestClass]
public class TimeServiceTests
{
    private static readonly DateTimeOffset DefaultUtcNow = new(2024, 01, 01, 12, 0, 0, TimeSpan.Zero);
    private FakeTimeProvider _fakeTimeProvider = null!;
    private ITimeService _timeService = null!;

    [TestInitialize]
    public void Setup()
    {
        _fakeTimeProvider = new FakeTimeProvider();
        _fakeTimeProvider.SetUtcNow(DefaultUtcNow);
        _timeService = new TimeService(_fakeTimeProvider);
    }

    [TestMethod]
    public void TimeService_WhenUsingEmptyConstructor_InitializesWithSystemTimeProvider()
    {
        var systemTimeService = new TimeService();
        var systemUtcNow = DateTimeOffset.UtcNow;

        var serviceTime = systemTimeService.CurrentTime;

        // Account for executing time
        Assert.IsTrue((serviceTime - systemUtcNow).Duration() < TimeSpan.FromSeconds(1));
    }

    [TestMethod]
    public void CurrentTime_DefaultIsProviderUtcNow()
    {
        var result = _timeService.CurrentTime;

        Assert.AreEqual(DefaultUtcNow, result);
    }

    [TestMethod]
    public void SetCurrentTime_ChangesCurrentTime()
    {
        var customTime = new DateTimeOffset(2023, 10, 27, 10, 0, 0, TimeSpan.FromHours(-3));

        _timeService.SetCurrentTime(customTime);
        var result = _timeService.CurrentTime;

        Assert.AreEqual(customTime, result);
    }

    [TestMethod]
    public void CurrentTime_AfterSetting_AdvancesWithFakeTime()
    {
        var customTime = new DateTimeOffset(2023, 10, 27, 10, 0, 0, TimeSpan.FromHours(-3));
        _timeService.SetCurrentTime(customTime);

        var advance = TimeSpan.FromSeconds(5);
        _fakeTimeProvider.Advance(advance);

        var result = _timeService.CurrentTime;
        var expectedTime = customTime.Add(advance);

        Assert.AreEqual(expectedTime, result);
    }

    [TestMethod]
    public void TimeService_InstancesAreIndependent()
    {
        var timeService1 = new TimeService(_fakeTimeProvider);
        var timeService2 = new TimeService(_fakeTimeProvider);
        var customTime1 = new DateTimeOffset(2030, 1, 1, 0, 0, 0, TimeSpan.FromHours(-3));

        timeService1.SetCurrentTime(customTime1);

        var result1 = timeService1.CurrentTime;
        var result2 = timeService2.CurrentTime;

        Assert.AreEqual(customTime1, result1);

        var expectedUtc = _fakeTimeProvider.GetUtcNow();
        Assert.AreEqual(expectedUtc, result2);
    }
}
