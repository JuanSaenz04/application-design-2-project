using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using DTOs.Request.Event;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Test;

[TestClass]
public class EventServiceTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IEventService _eventService = null!;
    private EventCreationDTO _eventExample = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        var eventRepository = new EventRepository(_context);

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<EventProfile>();
        }, NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();

        _eventService = new EventService(eventRepository, mapper);

        _eventExample = new EventCreationDTO
        {
            Name = "Example",
            Date = DateTime.Today,
            Time = TimeSpan.Zero,
            Capacity = 100,
            AdditionalCost = 1000
        };
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<EventService>(_eventService);
    }

    [TestMethod]
    public void GetEvents_ShouldReturnEmptyList_WhenNoEvents()
    {
        var events = _eventService.GetEvents();

        Assert.IsNotNull(events);
        Assert.AreEqual(0, events.Count());
    }

    [TestMethod]
    public void AddEvent_ShouldAddEvent()
    {
        _eventService.AddEvent(_eventExample);
        var events = _eventService.GetEvents();

        Assert.AreEqual(1, events.Count());
        Assert.IsTrue(events.Any(u => u.Name == "Example"));
    }

    [TestMethod]
    public void GetEventById_ShouldReturnEventSummary()
    {
        var eventId = _eventService.AddEvent(_eventExample);
        var result = _eventService.GetEventById(eventId);

        Assert.AreEqual("Example", result.Name);
    }

    [TestMethod]
    public void DeleteEvent_ShouldDeleteEvent()
    {
        var eventId = _eventService.AddEvent(_eventExample);

        _eventService.DeleteEvent(eventId);

        var events = _eventService.GetEvents();

        Assert.IsNotNull(events);
        Assert.AreEqual(0, events.Count());
    }
}
