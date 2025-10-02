using AutoMapper;
using DataAccess;
using DataAccess.Helpers;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using Domain;
using Domain.Enums;
using DTOs.Request.Ticket;
using Microsoft.Extensions.Logging.Abstractions;
using Services.Exceptions;
using Services.Interfaces;
using Services.Mapping;

namespace Services.Test;

[TestClass]
public class TicketServiceTest
{
    private TestDbContextFactory _dbContextFactory = null!;
    private SqlContext _context = null!;

    private IRepository<Ticket> _ticketRepository = null!;
    private IRepository<User> _userRepository = null!;
    private IRepository<Event> _eventRepository = null!;

    private ITicketService _ticketService = null!;
    private TicketCreationDTO _ticketExample = null!;

    [TestInitialize]
    public void Setup()
    {
        _dbContextFactory = new TestDbContextFactory();
        _context = _dbContextFactory.CreateDbContext();
        _ticketRepository = new TicketRepository(_context);
        _userRepository = new UserRepository(_context);
        _eventRepository = new EventRepository(_context);

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<TicketProfile>();
        }, NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();

        _ticketService = new TicketService(_ticketRepository, _eventRepository, mapper);

        _ticketExample = new TicketCreationDTO
        {
            VisitDate = DateTimeOffset.MinValue,
        };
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

    [TestMethod]
    public void BuyTicket_ShouldAddTicket()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        _userRepository.Add(user);

        _ticketService.BuyTicket(_ticketExample, user.UserId);
        var tickets = _ticketService.GetTickets(user.UserId);

        Assert.AreEqual(1, tickets.Count());
        Assert.IsTrue(tickets.Any(t => t.VisitDate == DateTimeOffset.MinValue));
    }

    [TestMethod]
    public void BuySpecialTicket_ShouldAddTicket()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        _userRepository.Add(user);

        var @event = new Event("Concert", DateTime.Today, TimeSpan.Zero, 1, 0);
        _eventRepository.Add(@event);
        _eventRepository.Save();

        var specialTicketExample = new SpecialTicketCreationDTO
        {
            VisitDate = DateTimeOffset.MinValue,
            EventId = @event.EventId,
        };

        _ticketService.BuySpecialTicket(specialTicketExample, user.UserId);
        var tickets = _ticketService.GetTickets(user.UserId);

        Assert.AreEqual(1, tickets.Count());
        Assert.IsTrue(tickets.Any(t => t.VisitDate == DateTimeOffset.MinValue && t.EventId == @event.EventId));
    }

    [TestMethod]
    public void BuySpecialTicket_WhenEventDoesNotExist_ShouldThrowException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        _userRepository.Add(user);

        var specialTicketExample = new SpecialTicketCreationDTO
        {
            VisitDate = DateTimeOffset.MinValue,
            EventId = Guid.NewGuid()
        };

        Assert.ThrowsException<NotFoundException<Event>>(() =>
        {
            _ticketService.BuySpecialTicket(specialTicketExample, user.UserId);
        });
    }

    [TestMethod]
    public void BuySpecialTicket_WhenExceedingCapacity_ShouldThrowException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        _userRepository.Add(user);

        var @event = new Event("Concert", DateTime.Today, TimeSpan.Zero, 1, 0);
        _eventRepository.Add(@event);
        _eventRepository.Save();

        var specialTicketExample1 = new SpecialTicketCreationDTO
        {
            VisitDate = DateTimeOffset.MinValue,
            EventId = @event.EventId,
        };

        var specialTicketExample2 = new SpecialTicketCreationDTO
        {
            VisitDate = DateTimeOffset.MinValue,
            EventId = @event.EventId,
        };

        _ticketService.BuySpecialTicket(specialTicketExample1, user.UserId);

        Assert.ThrowsException<EventCapacityExceededException>(() =>
        {
            _ticketService.BuySpecialTicket(specialTicketExample2, user.UserId);
        });
    }

    [TestMethod]
    public void GetTicketById_ShouldReturnTicketDetail()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        _userRepository.Add(user);

        var ticketId = _ticketService.BuyTicket(_ticketExample, user.UserId);
        var result = _ticketService.GetTicketById(ticketId, user.UserId);

        Assert.AreEqual(DateTimeOffset.MinValue, result.VisitDate);
    }

    [TestMethod]
    public void GetTicketById_WhenTicketDoesNotExist_ShouldThrowException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        _userRepository.Add(user);

        var nonExistentTicketId = Guid.NewGuid();
        Assert.ThrowsException<NotFoundException<Ticket>>(() =>
        {
            _ticketService.GetTicketById(nonExistentTicketId, user.UserId);
        });
    }

    [TestMethod]
    public void GetTicketById_WhenTicketDoesNotBelongToUser_ShouldThrowException()
    {
        var user1 = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        _userRepository.Add(user1);

        var user2 = new User("Pepe2", "Le dsdsds", "pepe2.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        _userRepository.Add(user2);

        var ticketId = _ticketService.BuyTicket(_ticketExample, user1.UserId);

        Assert.ThrowsException<NotFoundException<Ticket>>(() =>
        {
            _ticketService.GetTicketById(ticketId, user2.UserId);
        });
    }

    [TestMethod]
    public void CreateNFC_ShouldCreateNFC()
    {
        var user = new User("Test", "User", "test@mail.com", "password");
        _userRepository.Add(user);
        _userRepository.Save();

        var ticketId = _ticketService.CreateNFC(user.UserId);

        Assert.IsNotNull(ticketId);
        var ticket = _ticketRepository.GetById(ticketId.Value);
        Assert.AreEqual(TicketType.NFC, ticket?.Type);
    }

    [TestMethod]
    public void CreateNFC_IfNFCExists_ShouldReturnNull()
    {
        var user = new User("Test", "User", "test@mail.com", "password");
        _userRepository.Add(user);
        _userRepository.Save();

        _ticketService.CreateNFC(user.UserId);
        var secondTicketId = _ticketService.CreateNFC(user.UserId);

        Assert.IsNull(secondTicketId);
        var tickets = _ticketRepository.GetAll();
        Assert.AreEqual(1, tickets.Count());
    }
}
