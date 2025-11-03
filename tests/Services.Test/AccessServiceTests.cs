using DataAccess;
using DataAccess.Helpers;
using DataAccess.Interfaces;
using DataAccess.Repositories;
using DataAccess.Stores;
using Domain;
using Domain.Enums;
using DTOs.Request.Maintenance;
using Services.Exceptions;
using Services.Interfaces;

namespace Services.Test;

[TestClass]
public class AccessServiceTests
{
    private TestDbContextFactory _dbContextFactory = null!;
    private SqlContext _context = null!;
    private IRepository<Visit> _visitRepository = null!;
    private IRepository<Attraction> _attractionRepository = null!;
    private IRepository<User> _userRepository = null!;
    private IRepository<Ticket> _ticketRepository = null!;

    private ITimeService _timeService = null!;
    private IAccessService _accessService = null!;
    private IMaintenanceService _maintenanceService = null!;

    [TestInitialize]
    public void Setup()
    {
        _dbContextFactory = new TestDbContextFactory();
        _context = _dbContextFactory.CreateDbContext();
        _visitRepository = new VisitRepository(_context);
        _userRepository = new UserRepository(_context);
        _attractionRepository = new AttractionRepository(_context);
        var appSettingStore = new AppSettingStore(_context);
        _ticketRepository = new TicketRepository(_context);
        _timeService = new TimeService(appSettingStore);
        _timeService.SetCurrentTime(new DateTimeOffset(2024, 01, 01, 12, 0, 0, TimeSpan.Zero));

        var incidentRepository = new IncidentRepository(_context);
        var maintenanceRepository = new MaintenanceRepository(_context);

        var mapperConfig = new AutoMapper.MapperConfiguration(cfg =>
        {
            cfg.AddProfile<Services.Mapping.IncidentProfile>();
            cfg.AddProfile<Services.Mapping.AttractionProfile>();
            cfg.AddProfile<Services.Mapping.MaintenanceProfile>();
        }, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

        var mapper = mapperConfig.CreateMapper();
        var attractionService = new AttractionService(_attractionRepository, mapper, _timeService);

        _maintenanceService = new MaintenanceService(
            maintenanceRepository,
            _attractionRepository,
            mapper,
            _timeService,
            attractionService);

        _accessService = new AccessService(
            _attractionRepository,
            _ticketRepository,
            _visitRepository,
            _userRepository,
            _timeService);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context.Dispose();
        _dbContextFactory.Dispose();
    }

    private static Attraction BuildAttraction(
        Guid? id = null, int capacity = 10, int minAge = 0,
        bool isActive = true, bool hasActiveIncident = false)
    {
        var a = new Attraction
        {
            AttractionId = id ?? Guid.NewGuid(),
            Name = "Coaster",
            Description = "Fast!",
            Capacity = capacity,
            MinimumAge = minAge,
            Type = AttractionType.RollerCoaster,
            IsActive = isActive,
        };
        if (hasActiveIncident)
        {
            a.Incidents.Add(new Incident("Broken") { IsActive = true });
        }

        return a;
    }

    private static Ticket BuildGeneralTicket(Guid? id = null, User? owner = null, DateTimeOffset? visitDate = null)
    {
        return new Ticket
        {
            TicketId = id ?? Guid.NewGuid(),
            OwnerId = owner?.UserId ?? Guid.NewGuid(),
            VisitDate = visitDate ?? DateTimeOffset.Now
        };
    }

    private static Ticket BuildNFCTicket(Guid? id = null, User? owner = null, DateTimeOffset? visitDate = null)
    {
        return new Ticket
        {
            TicketId = id ?? Guid.NewGuid(),
            OwnerId = owner?.UserId ?? Guid.NewGuid(),
            VisitDate = visitDate ?? DateTimeOffset.Now,
            Type = TicketType.NFC
        };
    }

    private static Ticket BuildQRTicket(Guid? id = null, User? owner = null, DateTimeOffset? visitDate = null)
    {
        return new Ticket
        {
            TicketId = id ?? Guid.NewGuid(),
            OwnerId = owner?.UserId ?? Guid.NewGuid(),
            VisitDate = visitDate ?? DateTimeOffset.Now,
            Type = TicketType.QR
        };
    }

    [TestMethod]
    public void EnterAttraction_ValidTicket_EntersAttraction()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var visitDate = _timeService.CurrentTime;
        var ticket = BuildGeneralTicket(owner: user, visitDate: visitDate);

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        var visitId = _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);

        var createdVisit = _visitRepository
            .GetAll()
            .FirstOrDefault(v => v.TicketId == ticket.TicketId && v.UserId == user.UserId);

        Assert.IsNotNull(createdVisit);
        Assert.AreEqual(visitId, createdVisit.VisitId);
        Assert.AreEqual(_timeService.CurrentTime, createdVisit.EntryTime);
        Assert.AreEqual(1, attraction.Occupancy);
    }

    [TestMethod]
    public void ExitAttraction_ValidVisit_ExitsAttraction()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var visitDate = _timeService.CurrentTime;
        var ticket = BuildGeneralTicket(owner: user, visitDate: visitDate);

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        var visitId = _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);

        var visit = _visitRepository
            .GetAll()
            .FirstOrDefault(v => v.TicketId == ticket.TicketId && v.UserId == user.UserId);

        Assert.IsNotNull(visit);
        Assert.AreEqual(visitId, visit.VisitId);

        _accessService.ExitAttraction(visit.VisitId);

        var updatedVisit = _visitRepository.GetById(visit.VisitId);
        Assert.IsNotNull(updatedVisit);
        Assert.AreEqual(_timeService.CurrentTime, updatedVisit.ExitTime);
    }

    [TestMethod]
    public void ExitAttraction_VisitAlreadyExited_DoesNothing()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var visitDate = _timeService.CurrentTime;
        var ticket = BuildGeneralTicket(owner: user, visitDate: visitDate);

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);

        var visit = _visitRepository
            .GetAll()
            .FirstOrDefault(v => v.TicketId == ticket.TicketId && v.UserId == user.UserId);

        Assert.IsNotNull(visit);

        visit.ExitTime = visit.EntryTime.AddMinutes(5);
        _visitRepository.Update(visit);
        _visitRepository.Save();

        _accessService.ExitAttraction(visit.VisitId);

        var updatedVisit = _visitRepository.GetById(visit.VisitId);
        Assert.AreEqual(visit.EntryTime.AddMinutes(5), updatedVisit!.ExitTime);
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Attraction>))]
    public void EnterAttraction_InvalidAttraction_ThrowsNotFoundException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var visitDate = _timeService.CurrentTime;
        var ticket = BuildGeneralTicket(owner: user, visitDate: visitDate);

        _userRepository.Add(user);
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        var invalidAttractionId = Guid.NewGuid();

        _accessService.EnterAttraction(invalidAttractionId, ticket.TicketId);
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Ticket>))]
    public void EnterAttraction_InvalidTicket_ThrowsNotFoundException()
    {
        var attraction = BuildAttraction();
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        var invalidTicketId = Guid.NewGuid();
        _accessService.EnterAttraction(attraction.AttractionId, invalidTicketId);
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Visit>))]
    public void ExitAttraction_InvalidVisit_ThrowsNotFoundException()
    {
        var invalidVisitId = Guid.NewGuid();
        _accessService.ExitAttraction(invalidVisitId);
    }

    [TestMethod]
    [ExpectedException(typeof(NotFoundException<Attraction>))]
    public void ExitAttraction_VisitWithoutAttraction_ThrowsNotFoundException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var ticket = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime);
        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        var visit = new Visit(_timeService.CurrentTime, _timeService.CurrentTime, attraction, ticket, user)
        {
            VisitId = Guid.NewGuid(),
            TicketId = ticket.TicketId,
            UserId = user.UserId
        };
        _visitRepository.Add(visit);
        _visitRepository.Save();

        visit.AttractionVisited = null!;

        _accessService.ExitAttraction(visit.VisitId);
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionAccessDeniedException))]
    public void EnterAttraction_UserBelowMinimumAge_ThrowsAccessDeniedException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid(), BirthDate = _timeService.CurrentTime.AddYears(-5) };
        var attraction = BuildAttraction(minAge: 10);
        var visitDate = _timeService.CurrentTime;
        var ticket = BuildGeneralTicket(owner: user, visitDate: visitDate);

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionAccessDeniedException))]
    public void EnterAttraction_AttractionFull_ThrowsccessDeniedException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var visitDate = _timeService.CurrentTime;

        var attraction = BuildAttraction(capacity: 1);
        var ticket = BuildGeneralTicket(owner: user, visitDate: visitDate);

        var firstUser = new User("First", "User", "first@example.com", "Pass123!") { UserId = Guid.NewGuid() };
        var firstTicket = BuildGeneralTicket(owner: firstUser, visitDate: visitDate);

        _userRepository.Add(user);
        _userRepository.Add(firstUser);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Add(firstTicket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, firstTicket.TicketId);

        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionAccessDeniedException))]
    public void EnterAttraction_AttractionNotActiveOrWithIncident_ThrowsAccessDeniedException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var visitDate = _timeService.CurrentTime;

        var inactiveAttraction = BuildAttraction(isActive: false);
        var ticket = BuildGeneralTicket(owner: user, visitDate: visitDate);

        _userRepository.Add(user);
        _attractionRepository.Add(inactiveAttraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(inactiveAttraction.AttractionId, ticket.TicketId);
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionAccessDeniedException))]
    public void EnterAttraction_TicketNotValidForToday_ThrowsAccessDeniedException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var invalidDate = _timeService.CurrentTime.AddDays(-1);
        var ticket = BuildGeneralTicket(owner: user, visitDate: invalidDate);

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionAccessDeniedException))]
    public void EnterAttraction_AttractionUnderMaintenance_ThrowsAccessDeniedException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var visitDate = _timeService.CurrentTime;
        var ticket = BuildGeneralTicket(owner: user, visitDate: visitDate);

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        var maintenanceDto = new MaintenanceCreationDto
        {
            AttractionId = attraction.AttractionId,
            ScheduledStart = _timeService.CurrentTime,
            EstimatedDuration = TimeSpan.FromHours(3),
            Description = "Mantenimiento en curso"
        };

        _maintenanceService.ScheduleMaintenance(maintenanceDto);

        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);
    }

    [TestMethod]
    public void EnterAttraction_TicketWithinEventDuration_EntersSuccessfully()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!");
        var attraction = BuildAttraction();
        var visitDate = _timeService.CurrentTime.AddDays(2);
        var @event = new Event { Date = _timeService.CurrentTime.AddHours(-1) };
        @event.AddAttraction(attraction);

        _userRepository.Add(user);
        _userRepository.Save();
        var ticket = new SpecialEventTicket
        {
            TicketId = Guid.NewGuid(),
            OwnerId = user.UserId,
            VisitDate = visitDate,
            Event = @event,
        };
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionAccessDeniedException))]
    public void EnterAttraction_TicketWithoutAccess_ThrowsAccessDeniedException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var visitDate = _timeService.CurrentTime;
        var @event = new Event();

        var ticket = new SpecialEventTicket
        {
            TicketId = Guid.NewGuid(),
            OwnerId = user.UserId,
            VisitDate = visitDate,
            Event = @event,
        };

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionAccessDeniedException))]
    public void EnterAttraction_TicketInUse_ThrowsAccessDeniedException()
    {
        var user = new User("Pepe", "Le dsdsds", "pepe.dsdsds@gmail.com", "dsdsds222!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var visitDate = _timeService.CurrentTime;

        var ticket = new Ticket
        {
            TicketId = Guid.NewGuid(),
            OwnerId = user.UserId,
            VisitDate = visitDate
        };

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);
        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);
    }

    [TestMethod]
    public void EnterAttraction_NFCWithValidQR_EntersSuccessfully()
    {
        var user = new User("Test", "User", "test@example.com", "password123!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var nfcTicket = BuildNFCTicket(owner: user, visitDate: _timeService.CurrentTime);
        var qrTicket = BuildQRTicket(owner: user, visitDate: _timeService.CurrentTime);

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(nfcTicket);
        _ticketRepository.Add(qrTicket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, nfcTicket.TicketId);

        var createdVisit = _visitRepository.GetAll()
            .FirstOrDefault(v => v.TicketId == qrTicket.TicketId && v.UserId == user.UserId);

        Assert.IsNotNull(createdVisit);
        Assert.AreEqual(qrTicket.TicketId, createdVisit.TicketId);
        Assert.AreEqual(1, attraction.Occupancy);
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionAccessDeniedException))]
    public void EnterAttraction_NFCWithoutQRTickets_ThrowsException()
    {
        var user = new User("Test", "User", "test@example.com", "password123!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var nfcTicket = BuildNFCTicket(owner: user, visitDate: _timeService.CurrentTime);

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(nfcTicket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, nfcTicket.TicketId);
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionAccessDeniedException))]
    public void EnterAttraction_NFCWithInvalidQRTickets_ThrowsException()
    {
        var user = new User("Test", "User", "test@example.com", "password123!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var nfcTicket = BuildNFCTicket(owner: user, visitDate: _timeService.CurrentTime);
        var invalidQrTicket = BuildQRTicket(owner: user, visitDate: _timeService.CurrentTime.AddDays(-1));

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(nfcTicket);
        _ticketRepository.Add(invalidQrTicket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, nfcTicket.TicketId);
    }

    [TestMethod]
    public void EnterAttraction_NFCWithMultipleQRTickets_UsesFirstValid()
    {
        var user = new User("Test", "User", "test@example.com", "password123!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var nfcTicket = BuildNFCTicket(owner: user, visitDate: _timeService.CurrentTime);
        var invalidQrTicket = BuildQRTicket(owner: user, visitDate: _timeService.CurrentTime.AddDays(-1));
        var validQrTicket = BuildQRTicket(owner: user, visitDate: _timeService.CurrentTime);

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(nfcTicket);
        _ticketRepository.Add(invalidQrTicket);
        _ticketRepository.Add(validQrTicket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, nfcTicket.TicketId);

        var createdVisit = _visitRepository.GetAll()
            .FirstOrDefault(v => v.TicketId == validQrTicket.TicketId && v.UserId == user.UserId);
        Assert.IsNotNull(createdVisit);
        Assert.AreEqual(validQrTicket.TicketId, createdVisit.TicketId);
    }

    [TestMethod]
    public void EnterAttraction_NFCWithValidTicketForAnotherUser_OnlyUsesOwnedTickets()
    {
        var user1 = new User("Test", "User1", "test1@example.com", "password");
        var user2 = new User("Test", "User2", "test2@example.com", "password");

        var attraction = BuildAttraction();
        var nfcTicketUser1 = BuildNFCTicket(owner: user1, visitDate: _timeService.CurrentTime);
        var anotherNfcTicketUser1 = BuildNFCTicket(owner: user1, visitDate: _timeService.CurrentTime);
        var nfcTicketUser2 = BuildNFCTicket(owner: user2, visitDate: _timeService.CurrentTime);
        var qrTicketUser1 = BuildQRTicket(owner: user1, visitDate: _timeService.CurrentTime.AddDays(-10));
        var qrTicketUser2 = BuildQRTicket(owner: user2, visitDate: _timeService.CurrentTime);

        _userRepository.Add(user1);
        _userRepository.Add(user2);
        _userRepository.Save();
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(nfcTicketUser1);
        _ticketRepository.Add(nfcTicketUser2);
        _ticketRepository.Add(anotherNfcTicketUser1);
        _ticketRepository.Add(qrTicketUser1);
        _ticketRepository.Add(qrTicketUser2);
        _ticketRepository.Save();

        Assert.ThrowsException<AttractionAccessDeniedException>(() => _accessService.EnterAttraction(attraction.AttractionId, nfcTicketUser1.TicketId));
    }

    [TestMethod]
    [ExpectedException(typeof(AttractionAccessDeniedException))]
    public void EnterAttraction_UnsupportedTicketType_ThrowsccessDeniedException()
    {
        var user = new User("Test", "User", "test@example.com", "password123!") { UserId = Guid.NewGuid() };
        var attraction = BuildAttraction();
        var ticket = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime);
        ticket.Type = (TicketType)999222222;

        _userRepository.Add(user);
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);
    }

    [TestMethod]
    public void GetAllAttractionsVisitsBetweenDates_ReturnsCorrectCounts()
    {
        var attraction1 = BuildAttraction();
        var attraction2 = BuildAttraction();
        _attractionRepository.Add(attraction1);
        _attractionRepository.Add(attraction2);
        _attractionRepository.Save();

        var user = new User("Test", "User", "test@example.com", "password123!");
        _userRepository.Add(user);

        var ticket1 = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime);
        var visit1 = new Visit(_timeService.CurrentTime, null, attraction1, ticket1, user);
        var ticket2 = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime);
        var visit2 = new Visit(_timeService.CurrentTime, null, attraction1, ticket2, user);
        var ticket3 = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime);
        var visit3 = new Visit(_timeService.CurrentTime, null, attraction2, ticket3, user);

        _visitRepository.Add(visit1);
        _visitRepository.Add(visit2);
        _visitRepository.Add(visit3);
        _visitRepository.Save();

        var startDate = _timeService.CurrentTime.Date;
        var endDate = startDate.AddDays(1);
        var visitsByAttraction = _accessService.GetAllAttractionsVisitsBetweenDates(startDate, endDate);

        Assert.AreEqual(2, visitsByAttraction.Count());
        Assert.AreEqual(2, visitsByAttraction.First(r => r.AttractionId == attraction1.AttractionId).TotalVisits);
        Assert.AreEqual(1, visitsByAttraction.First(r => r.AttractionId == attraction2.AttractionId).TotalVisits);
    }

    [TestMethod]
    public void GetAllAttractionsVisitsBetweenDates_NoVisits_ReturnZero()
    {
        var attraction1 = BuildAttraction();
        var attraction2 = BuildAttraction();
        _attractionRepository.Add(attraction1);
        _attractionRepository.Add(attraction2);
        _attractionRepository.Save();

        var startDate = _timeService.CurrentTime;
        var endDate = startDate.AddDays(1);

        var visitsByAttraction = _accessService.GetAllAttractionsVisitsBetweenDates(startDate, endDate);

        Assert.AreEqual(2, visitsByAttraction.Count());
        Assert.AreEqual(0, visitsByAttraction.First(r => r.AttractionId == attraction1.AttractionId).TotalVisits);
        Assert.AreEqual(0, visitsByAttraction.First(r => r.AttractionId == attraction2.AttractionId).TotalVisits);
    }

    [TestMethod]
    public void GetAllAttractionsVisitsBetweenDates_WhenVisitsOutOfRange_VisitsArentAccountedFor()
    {
        var attraction1 = BuildAttraction();
        var attraction2 = BuildAttraction();
        _attractionRepository.Add(attraction1);
        _attractionRepository.Add(attraction2);
        _attractionRepository.Save();

        var user = new User("Test", "User", "test@user.com", "password123!");
        _userRepository.Add(user);

        var ticket1 = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime);
        var visit1 = new Visit(_timeService.CurrentTime, null, attraction1, ticket1, user);
        var ticket2 = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime);
        var visit2 = new Visit(_timeService.CurrentTime, null, attraction1, ticket2, user);
        var ticket3 = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime.AddDays(-10));
        var visit3 = new Visit(_timeService.CurrentTime.AddDays(-10), null, attraction2, ticket3, user);

        _visitRepository.Add(visit1);
        _visitRepository.Add(visit2);
        _visitRepository.Add(visit3);
        _visitRepository.Save();

        var startDate = _timeService.CurrentTime.AddDays(-1);
        var endDate = startDate.AddDays(1);

        var visitsByAttraction = _accessService.GetAllAttractionsVisitsBetweenDates(startDate, endDate);

        Assert.AreEqual(2, visitsByAttraction.Count());
        Assert.AreEqual(2, visitsByAttraction.First(r => r.AttractionId == attraction1.AttractionId).TotalVisits);
        Assert.AreEqual(0, visitsByAttraction.First(r => r.AttractionId == attraction2.AttractionId).TotalVisits);
    }

    [TestMethod]
    public void GetAllVisits_ReturnsAllVisits()
    {
        var attraction = BuildAttraction();
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();

        var user = new User("Test", "User", "test@mail.com", "password123!");
        _userRepository.Add(user);

        var ticket = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime);
        _ticketRepository.Add(ticket);
        _ticketRepository.Save();

        _accessService.EnterAttraction(attraction.AttractionId, ticket.TicketId);

        var visits = _accessService.GetAllUnexitedVisits();

        Assert.AreEqual(1, visits.Count());
        var visitDto = visits.First();
        Assert.AreEqual(attraction.Name, visitDto.AttractionName);
        Assert.AreEqual(user.Email, visitDto.UserEmail);
        Assert.AreEqual(_timeService.CurrentTime, visitDto.EntryTime);
    }

    [TestMethod]
    public void GetAllVisits_WhenVisitsWithExitTime_ExcludesThem()
    {
        var attraction = BuildAttraction();
        _attractionRepository.Add(attraction);
        _attractionRepository.Save();

        var user = new User("Test", "User", "test@mail.com", "password");
        _userRepository.Add(user);

        var ticket1 = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime);
        var ticket2 = BuildGeneralTicket(owner: user, visitDate: _timeService.CurrentTime);
        _ticketRepository.Add(ticket1);
        _ticketRepository.Add(ticket2);
        _ticketRepository.Save();

        var visitId = _accessService.EnterAttraction(attraction.AttractionId, ticket1.TicketId);
        _accessService.ExitAttraction(visitId);
        _accessService.EnterAttraction(attraction.AttractionId, ticket2.TicketId);

        var visits = _accessService.GetAllUnexitedVisits();
        Assert.AreEqual(1, visits.Count());
    }
}
