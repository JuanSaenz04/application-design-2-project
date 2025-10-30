using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using DataAccess.Stores;
using Domain;
using DTOs.Request.Attraction;
using DTOs.Request.Event;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Exceptions;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Test;

[TestClass]
public class EventServiceTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IEventService _eventService = null!;
    private IAttractionService _attractionService = null!;
    private EventCreationDTO _eventExample = null!;
    private ITimeService _timeService = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        var eventRepository = new EventRepository(_context);
        var attractionRepository = new AttractionRepository(_context);
        var appSettingStore = new AppSettingStore(_context);
        _timeService = new TimeService(appSettingStore);
        _timeService.SetCurrentTime(new DateTimeOffset(2024, 01, 01, 12, 0, 0, TimeSpan.Zero));

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<EventProfile>();
            cfg.AddProfile<AttractionProfile>();
        }, NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();

        _eventService = new EventService(eventRepository, attractionRepository, mapper);
        _attractionService = new AttractionService(attractionRepository, mapper, _timeService);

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
    public void GetEventById_ShouldReturnEventDetail()
    {
        var eventId = _eventService.AddEvent(_eventExample);
        var result = _eventService.GetEventById(eventId);

        Assert.AreEqual("Example", result.Name);
    }

    [TestMethod]
    public void GetEventById_WhenEventDoesNotExist_ShouldThrowException()
    {
        var nonExistentEventId = Guid.NewGuid();
        Assert.ThrowsException<NotFoundException<Event>>(() =>
        {
            _eventService.GetEventById(nonExistentEventId);
        });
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

    [TestMethod]
    public void DeleteEvent_WhenEventDoesNotExist_ShouldThrowException()
    {
        var nonExistentEventId = Guid.NewGuid();
        Assert.ThrowsException<NotFoundException<Event>>(() =>
        {
            _eventService.DeleteEvent(nonExistentEventId);
        });
    }

    [TestMethod]
    public void GetAttractions_ShouldReturnEmptyList_WhenNoAttractions()
    {
        var eventId = _eventService.AddEvent(_eventExample);

        var attractions = _eventService.GetAttractions(eventId);

        Assert.IsNotNull(attractions);
        Assert.AreEqual(0, attractions.Count());
    }

    [TestMethod]
    public void GetAttractions_WhenEventDoesNotExist_ShouldThrowException()
    {
        var nonExistentEventId = Guid.NewGuid();
        Assert.ThrowsException<NotFoundException<Event>>(() =>
        {
            _eventService.GetAttractions(nonExistentEventId);
        });
    }

    [TestMethod]
    public void AddAttraction_ShouldAddAttraction()
    {
        var attractionId = _attractionService.AddAttraction(new AttractionCreationDto()
        {
            Name = "Roller Coaster",
            Description = "A thrilling ride with twists and turns.",
            Capacity = 120,
            MinimumAge = 5,
            Type = "Show"
        });

        var dto = new AttractionIdDTO()
        {
            AttractionId = attractionId
        };

        var eventId = _eventService.AddEvent(_eventExample);

        _eventService.AddAttraction(eventId, dto);

        var attractions = _eventService.GetAttractions(eventId);

        Assert.AreEqual(1, attractions.Count());
        Assert.IsTrue(attractions.Any(a => a.Name == "Roller Coaster"));
    }

    [TestMethod]
    public void AddAttraction_WhenEventDoesNotExist_ShouldThrowException()
    {
        var nonExistentEventId = Guid.NewGuid();
        var attractionId = _attractionService.AddAttraction(new AttractionCreationDto()
        {
            Name = "Roller Coaster",
            Description = "A thrilling ride with twists and turns.",
            Capacity = 120,
            MinimumAge = 5,
            Type = "Show"
        });
        var dto = new AttractionIdDTO()
        {
            AttractionId = attractionId
        };

        Assert.ThrowsException<NotFoundException<Event>>(() =>
        {
            _eventService.AddAttraction(nonExistentEventId, dto);
        });
    }

    [TestMethod]
    public void AddAttraction_WhenAttractionDoesNotExist_ShouldThrowException()
    {
        var eventId = _eventService.AddEvent(_eventExample);

        var dto = new AttractionIdDTO()
        {
            AttractionId = Guid.NewGuid()
        };

        Assert.ThrowsException<NotFoundException<Attraction>>(() =>
        {
            _eventService.AddAttraction(eventId, dto);
        });
    }

    [TestMethod]
    public void DeleteAttraction_ShouldDeleteAttractionFromEvent()
    {
        var eventId = _eventService.AddEvent(_eventExample);
        var attractionId = _attractionService.AddAttraction(new AttractionCreationDto()
        {
            Name = "Roller Coaster",
            Description = "A thrilling ride with twists and turns.",
            Capacity = 120,
            MinimumAge = 5,
            Type = "Show"
        });
        var dto = new AttractionIdDTO()
        {
            AttractionId = attractionId
        };

        _eventService.AddAttraction(eventId, dto);

        _eventService.DeleteAttraction(eventId, attractionId);

        var attractions = _eventService.GetAttractions(eventId);

        Assert.IsNotNull(attractions);
        Assert.AreEqual(0, attractions.Count());
    }

    [TestMethod]
    public void DeleteAttraction_WhenEventDoesNotExist_ShouldThrowException()
    {
        var nonExistentEventId = Guid.NewGuid();
        var attractionId = _attractionService.AddAttraction(new AttractionCreationDto()
        {
            Name = "Roller Coaster",
            Description = "A thrilling ride with twists and turns.",
            Capacity = 120,
            MinimumAge = 5,
            Type = "Show"
        });

        Assert.ThrowsException<NotFoundException<Event>>(() =>
        {
            _eventService.DeleteAttraction(nonExistentEventId, attractionId);
        });
    }

    [TestMethod]
    public void DeleteAttraction_WhenAttractionDoesNotExist_ShouldThrowException()
    {
        var eventId = _eventService.AddEvent(_eventExample);
        var nonExistentAttractionId = Guid.NewGuid();

        Assert.ThrowsException<NotFoundException<Attraction>>(() =>
        {
            _eventService.DeleteAttraction(eventId, nonExistentAttractionId);
        });
    }

    [TestMethod]
    public void AddAttraction_WhenAttractionAlreadyAddedToAnotherEvent_ShouldAddAttractionToNewEvent()
    {
        var eventAId = _eventService.AddEvent(new EventCreationDTO
        {
            Name = "Event A     ",
            Date = DateTime.Today,
            Time = TimeSpan.Zero,
            Capacity = 100,
            AdditionalCost = 500
        });

        var eventBId = _eventService.AddEvent(new EventCreationDTO
        {
            Name = "Event B",
            Date = DateTime.Today,
            Time = TimeSpan.Zero,
            Capacity = 150,
            AdditionalCost = 800
        });

        var attractionId = _attractionService.AddAttraction(new AttractionCreationDto
        {
            Name = "Haunted House",
            Description = "A spooky walk-through attraction.",
            Capacity = 80,
            MinimumAge = 10,
            Type = "InteractiveZone"
        });

        _eventService.AddAttraction(eventAId, new AttractionIdDTO { AttractionId = attractionId });
        _eventService.AddAttraction(eventBId, new AttractionIdDTO { AttractionId = attractionId });

        var attractionsEventA = _eventService.GetAttractions(eventAId);
        var attractionsEventB = _eventService.GetAttractions(eventBId);
        Assert.AreEqual(1, attractionsEventA.Count());
        Assert.AreEqual(1, attractionsEventB.Count());
    }
}
