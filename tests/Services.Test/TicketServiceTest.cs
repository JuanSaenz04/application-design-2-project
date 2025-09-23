using DataAccess;
using DataAccess.Helpers;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using Domain;
using DTOs.Request.User;

namespace Services.Test;

[TestClass]
public class TicketServiceTest
{
    private TestDbContextFactory _dbContextFactory = null!;
    private SqlContext _context = null!;

    private IRepository<User> _userRepository = null!;

    private TicketService _ticketService = null!;

    [TestInitialize]
    public void Setup()
    {
        _dbContextFactory = new TestDbContextFactory();
        _context = _dbContextFactory.CreateDbContext();

        _ticketService = new TicketService();
        _userRepository = new UserRepository(_context);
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
