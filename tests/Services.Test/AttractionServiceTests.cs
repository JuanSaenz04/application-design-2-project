using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;
using DTOs.Request.Attraction;
using DTOs.Response.Incident;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Exceptions;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Test;

[TestClass]
public class AttractionServiceTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IAttractionService _attractionService = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        var attractionRepository = new AttractionRepository(_context);

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<AttractionProfile>();
            cfg.AddProfile<IncidentProfile>();
        }, NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();

        _attractionService = new AttractionService(attractionRepository, mapper);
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
        Assert.IsInstanceOfType<AttractionService>(_attractionService);
    }

    [TestMethod]
    public void GetAttractionsSummariesList_ShouldReturnEmptyList_WhenNoAttractions()
    {
        var attractions = _attractionService.GetAttractionSummaries();

        Assert.IsNotNull(attractions);
        Assert.AreEqual(0, attractions.Count());
    }

    [TestMethod]
    public void AddAttraction_ShouldAddCorrectly()
    {
        var attractionId = _attractionService.AddAttraction(new AttractionCreationDto()
        {
            Name = "Roller Coaster",
            Description = "A thrilling ride with twists and turns.",
            Capacity = 120,
            MinimumAge = 5,
            Type = "Show"
        });
        var attractions = _attractionService.GetAttractionSummaries();

        Assert.AreEqual(1, attractions.Count());
        Assert.IsTrue(attractions.Any(a => a.Name == "Roller Coaster"));
    }

    [TestMethod]
    [ExpectedException(typeof(UniqueConstraintViolatedException<Attraction>))]
    public void AddAttraction_WithAnExistingName_ShouldNotAdd()
    {
        _attractionService.AddAttraction(new AttractionCreationDto()
        {
            Name = "Roller Coaster",
            Description = "A thrilling ride with twists and turns.",
            Capacity = 120,
            MinimumAge = 5,
            Type = "Show"
        });
        _attractionService.AddAttraction(new AttractionCreationDto()
        {
            Name = "Roller Coaster",
            Description = "The second ones.",
            Capacity = 13,
            MinimumAge = 22,
            Type = "Show"
        });
        _ = _attractionService.GetAttractionSummaries();
    }

    [TestMethod]
    public void AskForAttractionById_ShouldReturnCorrectly()
    {
        _attractionService.AddAttraction(new AttractionCreationDto()
        {
            Name = "Roller Coaster",
            Description = "A thrilling ride with twists and turns.",
            Capacity = 120,
            MinimumAge = 5,
            Type = "Show"
        });
        var attractions = _attractionService.GetAttractionSummaries();
        var id = attractions.FirstOrDefault()!.AttractionId;
        var givenAttraction = _attractionService.GetAttractionById(id);

        Assert.IsNotNull(givenAttraction);
        Assert.IsTrue(givenAttraction.Name == "Roller Coaster");
        Assert.IsTrue(givenAttraction.Description == "A thrilling ride with twists and turns.");
        Assert.IsTrue(givenAttraction.Capacity == 120);
        Assert.IsTrue(givenAttraction.MinimumAge == 5);
        Assert.IsTrue(givenAttraction.Type == "Show");
    }

    [TestMethod]
    public void UpdateAttraction_ShouldUpdateCorrectly()
    {
        var dto = new AttractionCreationDto
        {
            Name = "House",
            Description = "Scary",
            Capacity = 50,
            MinimumAge = 12,
            Type = "Show"
        };
        _attractionService.AddAttraction(dto);

        var created = _attractionService.GetAttractionSummaries().First();
        var updatedDto = new AttractionCreationDto
        {
            Name = "House Deluxe",
            Description = "Even scarier!",
            Capacity = 60,
            MinimumAge = 15,
            Type = "Show"
        };
        _attractionService.UpdateAttraction(created.AttractionId, updatedDto);
        var updated = _attractionService.GetAttractionById(created.AttractionId);
        Assert.IsNotNull(updated);
        Assert.AreEqual("House Deluxe", updated.Name);
        Assert.AreEqual("Even scarier!", updated.Description);
        Assert.AreEqual(60, updated.Capacity);
        Assert.AreEqual(15, updated.MinimumAge);
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Attraction>))]
    public void UpdateAttraction_WithAnUnexistingId_ShouldThrowError()
    {
        var dto = new AttractionCreationDto
        {
            Name = "House",
            Description = "Scary",
            Capacity = 50,
            MinimumAge = 12,
            Type = "Show"
        };
        _attractionService.AddAttraction(dto);
        _ = _attractionService.GetAttractionSummaries().First();
        var updatedDto = new AttractionCreationDto
        {
            Name = "House Deluxe",
            Description = "Even scarier!",
            Capacity = 60,
            MinimumAge = 15,
            Type = "Show"
        };
        _attractionService.UpdateAttraction(Guid.Empty, updatedDto);
    }

    [TestMethod]
    public void DeleteAttraction_ShouldRemoveCorrectly()
    {
        _attractionService.AddAttraction(new AttractionCreationDto
        {
            Name = "Train",
            Description = "A giant train",
            Capacity = 80,
            MinimumAge = 0,
            Type = "Show"
        });
        var created = _attractionService.GetAttractionSummaries().First();

        _attractionService.DeleteAttraction(created.AttractionId);

        var all = _attractionService.GetAttractionSummaries();
        Assert.AreEqual(0, all.Count());
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Attraction>))]
    public void DeleteAttraction_ThatNotExists_ShouldThrowError()
    {
        _attractionService.AddAttraction(new AttractionCreationDto
        {
            Name = "Train",
            Description = "A giant train",
            Capacity = 83,
            MinimumAge = 0,
            Type = "Show"
        });
        _ = _attractionService.GetAttractionSummaries().First();

        _attractionService.DeleteAttraction(Guid.Empty);

        var all = _attractionService.GetAttractionSummaries();
        Assert.AreEqual(0, all.Count());
    }

    [TestMethod]
    public void GetIncidentsOfAttraction_ShouldReturnEmptyList_WhenNoIncidents()
    {
        _attractionService.AddAttraction(new AttractionCreationDto
        {
            Name = "Train",
            Description = "A giant train",
            Capacity = 80,
            MinimumAge = 0,
            Type = "Show"
        });
        var created = _attractionService.GetAttractionSummaries().First();

        var incidents = _attractionService.GetIncidentsOfAttraction(created.AttractionId);

        Assert.IsNotNull(incidents);
        Assert.AreEqual(0, incidents.Count());
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Attraction>))]
    public void GetIncidentsOfAttraction_WithAnUnexistingId_ShouldThrowError()
    {
        _attractionService.GetIncidentsOfAttraction(Guid.Empty);
    }

    [TestMethod]
    public void AddIncidentToAttraction_ShouldAddCorrectly()
    {
        _attractionService.AddAttraction(new AttractionCreationDto
        {
            Name = "Train",
            Description = "A giant train",
            Capacity = 80,
            MinimumAge = 0,
            Type = "Show"
        });
        var created = _attractionService.GetAttractionSummaries().First();
        var incident = new IncidentDto
        {
            Reason = "test",
            IsActive = true
        };
        _attractionService.AddIncidentToAttraction(created.AttractionId, incident);

        var incidents = _attractionService.GetIncidentsOfAttraction(created.AttractionId);

        Assert.IsNotNull(incidents);
        Assert.AreEqual(1, incidents.Count());
        Assert.IsTrue(incidents.Any(i => i.Reason == "test"));
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Attraction>))]
    public void AddIncidentToAttraction_WithAnUnexistingAttraction_ShouldThrowNotFoundException()
    {
        var incident = new IncidentDto
        {
            Reason = "test",
            IsActive = true
        };
        _attractionService.AddIncidentToAttraction(Guid.Empty, incident);
    }

    [TestMethod]
    [ExpectedException(typeof(UniqueConstraintViolatedException<Incident>))]
    public void AddIncidentToAttraction_Twice_ShouldNotAdd()
    {
        _attractionService.AddAttraction(new AttractionCreationDto
        {
            Name = "Train",
            Description = "A giant train",
            Capacity = 80,
            MinimumAge = 0,
            Type = "Show"
        });
        var created = _attractionService.GetAttractionSummaries().First();
        var incident = new IncidentDto
        {
            Reason = "test",
            IsActive = true
        };
        _attractionService.AddIncidentToAttraction(created.AttractionId, incident);
        _attractionService.AddIncidentToAttraction(created.AttractionId, incident);
    }

    [TestMethod]
    [ExpectedException(typeof(UniqueConstraintViolatedException<Attraction>))]
    public void UpdateAttraction_WithAnExistingName_ShouldNotUpdate()
    {
        _attractionService.AddAttraction(new AttractionCreationDto()
        {
            Name = "Roller Coaster",
            Description = "A thrilling ride with twists and turns.",
            Capacity = 120,
            MinimumAge = 5,
            Type = "Show"
        });
        _attractionService.AddAttraction(new AttractionCreationDto()
        {
            Name = "House",
            Description = "Scary",
            Capacity = 50,
            MinimumAge = 12,
            Type = "Show"
        });
        var attraction = _attractionService.GetAttractionSummaries().First(a => a.Name == "House");
        var updatedDto = new AttractionCreationDto
        {
            Name = "Roller Coaster",
            Description = "Even scarier!",
            Capacity = 60,
            MinimumAge = 15,
            Type = "Show"
        };
        _attractionService.UpdateAttraction(attraction.AttractionId, updatedDto);
    }
}
