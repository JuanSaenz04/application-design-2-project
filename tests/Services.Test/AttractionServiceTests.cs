using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using DTOs.Response.Attraction;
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
}
