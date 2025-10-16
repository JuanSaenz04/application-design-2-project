using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using DataAccess.Stores;
using Domain;
using DTOs.Request.Maintenance;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Exceptions;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Test;

[TestClass]
public class MaintenanceServiceTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IRepository<Maintenance> _maintenanceRepository = null!;
    private IRepository<Attraction> _attractionRepository = null!;
    private IRepository<Incident> _incidentRepository = null!;
    private IMaintenanceService _maintenanceService = null!;
    private IIncidentService _incidentService = null!;
    private ITimeService _timeService = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<IncidentProfile>();
            cfg.AddProfile<AttractionProfile>();
            cfg.AddProfile<MaintenanceProfile>();
        }, NullLoggerFactory.Instance);

            var mapper = mapperConfig.CreateMapper();
            var appSettingStore = new AppSettingStore(_context);
            _attractionRepository = new AttractionRepository(_context);
            _incidentRepository = new IncidentRepository(_context);
            _maintenanceRepository = new MaintenanceRepository(_context);
            _timeService = new TimeService(appSettingStore);
            _incidentService = new IncidentService(_incidentRepository, mapper);
            _maintenanceService = new MaintenanceService(_maintenanceRepository, _attractionRepository, _incidentRepository, mapper, _timeService);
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
        Assert.IsInstanceOfType<MaintenanceService>(_maintenanceService);
    }

    [TestMethod]
    public void ScheduleMaintenance_ValidData_CreatesMaintenanceAndIncident()
    {
        var attraction = new Attraction { AttractionId = Guid.NewGuid(), Name = "TestAtr", IsActive = true };
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();

        var dto = new MaintenanceCreationDto
        {
            AttractionId = attraction.AttractionId,
            ScheduledStart = _timeService.CurrentTime.AddDays(1),
            EstimatedDuration = TimeSpan.FromHours(2),
            Description = "Mantenimiento prueba"
        };

        var maintenanceId = _maintenanceService.ScheduleMaintenance(dto);

        var maintenance = _maintenanceRepository.GetById(maintenanceId);
        Assert.IsNotNull(maintenance);
        Assert.AreEqual(attraction.AttractionId, maintenance.AttractionId);
        Assert.AreEqual(dto.Description, maintenance.Description);

        var incident = _incidentRepository.GetAll().FirstOrDefault(i => i.Reason == dto.Description || (i.Reason?.Contains("Mantenimiento") ?? false));
        Assert.IsNotNull(incident);
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Attraction>))]
    public void ScheduleMaintenance_AttractionNotFound_ThrowsNotFoundException()
    {
        var dto = new MaintenanceCreationDto
        {
            AttractionId = Guid.NewGuid(),
            ScheduledStart = _timeService.CurrentTime.AddDays(1),
            EstimatedDuration = TimeSpan.FromHours(1),
            Description = "Test"
        };
        _maintenanceService.ScheduleMaintenance(dto);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ScheduleMaintenance_PastScheduledStart_ThrowsInvalidOperationException()
    {
        var attraction = new Attraction { AttractionId = Guid.NewGuid(), Name = "TestAtr2", IsActive = true };
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();

        var dto = new MaintenanceCreationDto
        {
            AttractionId = attraction.AttractionId,
            ScheduledStart = _timeService.CurrentTime.AddMinutes(-30),
            EstimatedDuration = TimeSpan.FromHours(1),
            Description = "Test pasado"
        };

        _maintenanceService.ScheduleMaintenance(dto);
    }

    [TestMethod]
    public void GetMaintenanceById_ExistingId_ReturnsDto()
    {
        var attraction = new Attraction { AttractionId = Guid.NewGuid(), Name = "attraction", IsActive = true };
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();

        var maintenance = new Maintenance
        {
            Id = Guid.NewGuid(),
            AttractionId = attraction.AttractionId,
            Description = "Check problems",
            ScheduledStart = _timeService.CurrentTime.AddDays(1),
            EstimatedDuration = TimeSpan.FromHours(2)
        };

        _maintenanceRepository.Add(maintenance);
        _maintenanceRepository.Save();

        var dto = _maintenanceService.GetMaintenanceById(maintenance.Id);

        Assert.IsNotNull(dto);
        Assert.AreEqual(maintenance.Id, dto.Id);
        Assert.AreEqual(maintenance.Description, dto.Description);
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Maintenance>))]
    public void GetMaintenanceById_NonExisting_ThrowsNotFoundException()
    {
        _maintenanceService.GetMaintenanceById(Guid.NewGuid());
    }

    [TestMethod]
    public void GetAllMaintenances_NoMaintenances_ReturnsEmptyList()
    {
        var result = _maintenanceService.GetAllMaintenances();

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count());
    }

    [TestMethod]
    public void GetAllMaintenances_WithMaintenances_ReturnsAllMapped()
    {
        var attraction = new Attraction { AttractionId = Guid.NewGuid(), Name = "A", IsActive = true };
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();

        var maintenance1 = new Maintenance
        {
            Id = Guid.NewGuid(),
            AttractionId = attraction.AttractionId,
            Description = "Maintenance 1",
            ScheduledStart = _timeService.CurrentTime.AddDays(1),
            EstimatedDuration = TimeSpan.FromHours(2)
        };

        var maintenance2 = new Maintenance
        {
            Id = Guid.NewGuid(),
            AttractionId = attraction.AttractionId,
            Description = "Maintenance 2",
            ScheduledStart = _timeService.CurrentTime.AddDays(2),
            EstimatedDuration = TimeSpan.FromHours(3)
        };

        _maintenanceRepository.Add(maintenance1);
        _maintenanceRepository.Add(maintenance2);
        _maintenanceRepository.Save();

        var result = _maintenanceService.GetAllMaintenances();

        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count());
    }
}