using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;
using DTOs.Response.Incident;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Exceptions;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Test;

[TestClass]
public class IncidentServiceTests
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private IIncidentService _incidentService = null!;
    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        var incidentRepository = new IncidentRepository(_context);

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<IncidentProfile>();
        }, NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();

        _incidentService = new IncidentService(incidentRepository, mapper);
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
        Assert.IsInstanceOfType<IncidentService>(_incidentService);
    }

    [TestMethod]
    public void GetIncidentsSummariesList_ShouldReturnEmptyList_WhenNoIncidents()
    {
        var incidents = _incidentService.GetIncidents();

        Assert.IsNotNull(incidents);
        Assert.AreEqual(0, incidents.Count());
    }

    [TestMethod]
    public void AddIncident_ShouldAddIncident()
    {
        _incidentService.AddIncident(new IncidentDto() { Reason = "Example" });
        var incidents = _incidentService.GetIncidents();

        Assert.AreEqual(1, incidents.Count());
        Assert.IsTrue(incidents.Any(i => i.Reason == "Example"));
    }

    [TestMethod]
    public void AskForIncidentyId_ShouldReturnCorrectly()
    {
        _incidentService.AddIncident(new IncidentDto()
        {
            Reason = "Example",
        });
        var incidents = _incidentService.GetIncidents();
        var id = incidents.FirstOrDefault()!.IncidentId;
        var givenIncident = _incidentService.GetIncidentById(id);

        Assert.IsNotNull(givenIncident);
        Assert.IsTrue(givenIncident.Reason.Equals("Example"));
    }

    [TestMethod]
    public void UpdateIncident_ShouldUpdateCorrectly()
    {
        var dto = new IncidentDto() { Reason = "House", IsActive = true };

        _incidentService.AddIncident(dto);

        var created = _incidentService.GetIncidents().First();
        var updatedDto = new IncidentDto()
        {
            Reason = "House Deluxe",
            IsActive = false
        };
        _incidentService.UpdateIncident(created.IncidentId, updatedDto);
        var updated = _incidentService.GetIncidentById(created.IncidentId);
        Assert.IsNotNull(updated);
        Assert.AreEqual("House Deluxe", updated.Reason);
        Assert.IsFalse(updated.IsActive);
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Incident>))]
    public void UpdateIncident_WithAnUnexistingId_ShouldThrowError()
    {
        var dto = new IncidentDto() { Reason = "House", IsActive = true };
        _incidentService.AddIncident(dto);
        _incidentService.UpdateIncident(Guid.Empty, dto);
    }

    [TestMethod]
    public void DeleteIncident_ShouldRemoveCorrectly()
    {
        var dto = new IncidentDto() { Reason = "House", IsActive = true };
        _incidentService.AddIncident(dto);
        var id = _incidentService.GetIncidents().First().IncidentId;
        _incidentService.DeleteIncident(id);

        var all = _incidentService.GetIncidents();
        Assert.AreEqual(0, all.Count());
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Incident>))]
    public void DeleteIncident_ThatNotExists_ShouldThrowError()
    {
        var dto = new IncidentDto() { Reason = "House", IsActive = true };
        _incidentService.AddIncident(dto);
        _incidentService.DeleteIncident(Guid.Empty);
    }
}
