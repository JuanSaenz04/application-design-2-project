using DataAccess.Interfaces;
using Domain;
using Domain.Enums;
using Services.Exceptions;
using Services.Interfaces;
public class AccessService(IRepository<Attraction> attractions, IRepository<Ticket> tickets, IRepository<Visit> visits, IRepository<User> users, ITimeService clock, IMaintenanceService maintenanceService) : IAccessService
{
    private readonly IRepository<Attraction> _attractions = attractions;
    private readonly IRepository<Ticket> _tickets = tickets;
    private readonly IRepository<Visit> _visits = visits;
    private readonly IRepository<User> _users = users;
    private readonly IMaintenanceService _maintenanceService = maintenanceService;
    private readonly ITimeService _clock = clock;
    public Guid EnterAttraction(Guid attractionId, Guid ticketId)
    {
        var attraction = _attractions.GetById(attractionId) ?? throw new NotFoundException<Attraction>(attractionId);
        var ticket = _tickets.GetById(ticketId) ?? throw new NotFoundException<Ticket>(ticketId);

        switch (ticket.Type)
        {
            case TicketType.QR:
                return EnterAttractionWithQR(attraction, ticket);
            case TicketType.NFC:
                return EnterAttractionWithNFC(attraction, ticket);
            default:
                throw new AttractionAccessDeniedException($"Unsupported ticket type: {ticket.Type}");
        }
    }

    private Guid EnterAttractionWithQR(Attraction attraction, Ticket ticket)
    {
        EnsureTicketIsNotInUse(ticket);
        EnsureAttractionAcceptsEntries(attraction);
        EnsureAttractionNotUnderMaintenance(attraction);
        EnsureTicketValidForToday(ticket);
        EnsureMinimumAge(ticket, attraction);
        EnsureAccessAllowed(ticket, attraction);
        EnsureAttractionHasCapacityLeft(attraction);

        var visit = new Visit(
            entryTime: _clock.CurrentTime,
            exitTime: null,
            attractionVisited: attraction,
            ticketUsed: ticket,
            visitor: _users.GetById(ticket.OwnerId)!)
        {
            TicketId = ticket.TicketId,
            UserId = ticket.OwnerId
        };

        _attractions.Update(attraction);
        _visits.Add(visit);

        _attractions.Save();
        _visits.Save();
        return visit.VisitId;
    }

    private Guid EnterAttractionWithNFC(Attraction attraction, Ticket nfcTicket)
    {
        var userQRTickets = _tickets
            .GetAll(t => t.Type == TicketType.QR && t.OwnerId == nfcTicket.OwnerId)
            .ToList();

        Exception? lastException = null;
        foreach (var qrTicket in userQRTickets)
        {
            try
            {
                Guid visitId = EnterAttractionWithQR(attraction, qrTicket);
                return visitId;
            }
            catch (Exception ex)
            {
                lastException = ex;
            }
        }

        var errorMessage = lastException?.Message ?? "No valid QR tickets found for NFC access";
        throw new AttractionAccessDeniedException(errorMessage);
    }

    private void EnsureAttractionHasCapacityLeft(Attraction attraction)
    {
        if (!attraction.TryEnter(_clock.CurrentTime))
        {
            throw new AttractionAccessDeniedException("Attraction at full capacity");
        }
    }

    private void EnsureAttractionNotUnderMaintenance(Attraction attraction)
    {
        if (_maintenanceService.IsAttractionUnderMaintenance(attraction.AttractionId))
        {
            throw new AttractionAccessDeniedException("The attraction is under maintenance.");
        }
    }

    public void ExitAttraction(Guid visitId)
    {
        var visit = _visits.GetById(visitId) ?? throw new NotFoundException<Visit>(visitId);
        var attraction = visit.AttractionVisited ?? throw new NotFoundException<Attraction>(visitId);

        if (visit.ExitTime is not null)
        {
            return;
        }

        visit.ExitTime = _clock.CurrentTime;

        _attractions.Update(attraction);
        _visits.Update(visit);
        _attractions.Save();
        _visits.Save();
    }

    public IEnumerable<AttractionReportDto> GetAllAttractionsVisitsBetweenDates(DateTimeOffset startDate, DateTimeOffset endDate)
    {
        var filteredVisits = _visits
            .GetAll(v => v.EntryTime >= startDate && v.EntryTime <= endDate)
            .Select(v => new { v.AttractionVisited.AttractionId })
            .ToList();

        var result = _attractions
            .GetAll()
            .GroupJoin(
                filteredVisits,
                a => a.AttractionId,
                v => v.AttractionId,
                (a, g) => new AttractionReportDto
                {
                    AttractionId = a.AttractionId,
                    Name = a.Name,
                    TotalVisits = g.Count()
                })
            .OrderByDescending(r => r.TotalVisits)
            .ThenBy(r => r.Name)
            .ToList();

        return result;
    }

    private void EnsureAttractionAcceptsEntries(Attraction a)
    {
        if (!a.IsActive || a.HasActiveIncident(_clock.CurrentTime))
        {
            throw new AttractionAccessDeniedException("The attraction is not accepting entries.");
        }
    }

    private void EnsureTicketValidForToday(Ticket t)
    {
        if (!t.IsValidForDate(_clock.CurrentTime))
        {
            throw new AttractionAccessDeniedException("Ticket not valid for today");
        }
    }

    private void EnsureMinimumAge(Ticket t, Attraction a)
    {
        var owner = _users.GetById(t.OwnerId) ?? throw new NotFoundException<User>(t.OwnerId);
        var age = owner.GetAge();
        if (age < a.MinimumAge)
        {
            throw new AttractionAccessDeniedException("Minimum age not met");
        }
    }

    private static void EnsureAccessAllowed(Ticket t, Attraction a)
    {
        if (!t.ProvidesAccessToAttraction(a))
        {
            throw new AttractionAccessDeniedException("The ticket does not provide access to this attraction");
        }
    }

    private void EnsureTicketIsNotInUse(Ticket t)
    {
        if (_visits.GetAll().Any(v => v.TicketId == t.TicketId && v.ExitTime is null))
        {
            throw new AttractionAccessDeniedException("Ticket is already in use");
        }
    }
}
