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
}