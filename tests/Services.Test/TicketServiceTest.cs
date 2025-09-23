using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using Domain;
using DTOs.Request.User;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Mapping;

namespace Services.Test;

[TestClass]
public class TicketServiceTest
{
    private TestDbContextFactory _dbContextFactory = null!;
    private SqlContext _context = null!;

    private IRepository<Ticket> _ticketRepository = null!;
    private IRepository<User> _userRepository = null!;

    private TicketService _ticketService = null!;

    [TestInitialize]
    public void Setup()
    {
        _dbContextFactory = new TestDbContextFactory();
        _context = _dbContextFactory.CreateDbContext();
        _ticketRepository = new TicketRepository(_context);
        _userRepository = new UserRepository(_context);

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<TicketProfile>();
        }, NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();

        _ticketService = new TicketService(_ticketRepository, mapper);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _dbContextFactory.Dispose();
    }

    [TestMethod]
    public void Constructor_ShouldCreateInstance()
    {
        Assert.IsInstanceOfType<TicketService>(_ticketService);
    }

    [TestMethod]
    public void GetTickets_ShouldReturnEmptyList_WhenNoTickets()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        _userRepository.Add(user);

        var tickets = _ticketService.GetTickets(user.UserId);

        Assert.IsNotNull(tickets);
        Assert.AreEqual(0, tickets.Count());
    }
}
