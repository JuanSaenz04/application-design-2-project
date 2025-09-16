using DataAccess;
using DataAccess.Helpers;
using DataAccess.Repositories;
using Domain;
using Domain.Enums;

[TestClass]
public class TicketRepositoryTest
{
    private TestDbContextFactory _factory = null!;
    private SqlContext _context = null!;
    private TicketRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        _factory = new TestDbContextFactory();
        _context = _factory.CreateDbContext();
        _repository = new TicketRepository(_context);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void Add_ShouldPersistTicket()
    {
        var newTicket = new Ticket()
        {
            OwnerId = Guid.NewGuid(),
            Owner = new User("Owner", "User", "owner@example.com", "dsdsdsd22w21!"),
            Type = TicketType.QR
        };

        _repository.Add(newTicket);
        _repository.Save();

        var retrievedTicket = _repository.GetAll().FirstOrDefault();
        Assert.IsNotNull(retrievedTicket);
        Assert.AreEqual(TicketType.QR, retrievedTicket.Type);
    }

    [TestMethod]
    public void GetAll_WhenNoTickets_ShouldReturnEmpty()
    {
        var tickets = _repository.GetAll();

        Assert.IsNotNull(tickets);
        Assert.IsFalse(tickets.Any());
    }

    [TestMethod]
    public void GetAll_WithMultipleTickets_ShouldReturnAll()
    {
        var newTicket1 = new Ticket()
        {
            OwnerId = Guid.NewGuid(),
            Owner = new User("Owner", "User", "owner@example.com", "dsdsdsd22w21!"),
            Type = TicketType.QR
        };
        var newTicket2 = new Ticket()
        {
            OwnerId = Guid.NewGuid(),
            Owner = new User("Owner2", "User2", "owner2@example.com", "dsdsdsd22w21!"),
            Type = TicketType.QR
        };
        _repository.Add(newTicket1);
        _repository.Add(newTicket2);
        _repository.Save();

        var tickets = _repository.GetAll();

        Assert.AreEqual(2, tickets.Count());
    }

    [TestMethod]
    public void GetById_WithExistingTicket_ShouldReturnTicket()
    {
        var ticketToAdd = new Ticket()
        {
            OwnerId = Guid.NewGuid(),
            Owner = new User("Test", "User", "findme@test.com", "pass"),
            Type = TicketType.QR
        };
        _repository.Add(ticketToAdd);
        _repository.Save();

        var foundTicket = _repository.GetById(ticketToAdd.TicketId);

        Assert.IsNotNull(foundTicket);
        Assert.AreEqual(ticketToAdd.Owner.Email, foundTicket.Owner.Email);
    }

    [TestMethod]
    public void GetById_WithNonExistentTicket_ShouldReturnNull()
    {
        var nonExistentId = Guid.NewGuid();

        var foundTicket = _repository.GetById(nonExistentId);

        Assert.IsNull(foundTicket);
    }

    [TestMethod]
    public void Update_ShouldModifyExistingTicket()
    {
        var originalTicket = new Ticket()
        {
            OwnerId = Guid.NewGuid(),
            Owner = new User("Original", "Name", "update@test.com", "pass"),
            Type = TicketType.QR
        };
        _repository.Add(originalTicket);
        _repository.Save();

        originalTicket.Type = TicketType.NFC;
        _repository.Update(originalTicket);

        var ticketFromDb = _repository.GetById(originalTicket.TicketId);
        Assert.IsNotNull(ticketFromDb);
        Assert.AreEqual(TicketType.NFC, ticketFromDb.Type);
    }

    [TestMethod]
    public void Delete_WithExistingTicket_ShouldRemoveTicket()
    {
        var ticketToDelete = new Ticket()
        {
            OwnerId = Guid.NewGuid(),
            Owner = new User("Delete", "Me", "deleteme@test.com", "pass"),
            Type = TicketType.QR
        };
        _repository.Add(ticketToDelete);
        _repository.Save();

        _repository.Delete(ticketToDelete.TicketId);
        _repository.Save();

        var ticketFromDb = _repository.GetById(ticketToDelete.TicketId);
        Assert.IsNull(ticketFromDb);
    }

    [TestMethod]
    public void Delete_WithNonExistentTicket_ShouldNotThrowException()
    {
        var nonExistentId = Guid.NewGuid();

        _repository.Delete(nonExistentId);
    }

    [TestMethod]
    public void GetAll_WithPredicate_ShouldReturnFilteredTickets()
    {
        var ticket1 = new Ticket()
        {
            OwnerId = Guid.NewGuid(),
            Owner = new User("User1", "Test", "test1@mail.com", "pass"),
            Type = TicketType.QR
        };
        var ticket2 = new Ticket()
        {
            OwnerId = Guid.NewGuid(),
            Owner = new User("User2", "Test", "test2@mail.com", "pass"),
            Type = TicketType.QR
        };
        _repository.Add(ticket1);
        _repository.Add(ticket2);
        _repository.Save();

        var filteredTickets = _repository.GetAll(t => t.Owner.Email.StartsWith("test1"));

        Assert.AreEqual(1, filteredTickets.Count());
        Assert.IsTrue(filteredTickets.All(t => t.Owner.Email.StartsWith("test1")));
    }
}
