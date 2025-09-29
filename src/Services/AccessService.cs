using DataAccess.Interfaces;
using Domain;
using Services.Exceptions;
using Services.Interfaces;
public class AccessService(IRepository<Attraction> attractions, IRepository<Ticket> tickets, IRepository<Visit> visits, IRepository<User> users, ITimeService clock) : IAccessService
{
    private readonly IRepository<Attraction> _attractions = attractions;
    private readonly IRepository<Ticket> _tickets = tickets;
    private readonly IRepository<Visit> _visits = visits;
    private readonly IRepository<User> _users = users;
    private readonly ITimeService _clock = clock;
    public void EnterAttraction(Guid attractionId, Guid ticketId)
    {
        var attraction = _attractions.GetById(attractionId) ?? throw new NotFoundException<Attraction>(attractionId);
        var ticket = _tickets.GetById(ticketId) ?? throw new NotFoundException<Ticket>(ticketId);

        EnsureAttractionAcceptsEntries(attraction);
        EnsureTicketValidForToday(ticket);
        EnsureMinimumAge(ticket, attraction);
        EnsureAccessAllowed(ticket, attraction);

        if (!attraction.TryEnter())
        {
            throw new ArgumentException("Attraction at full capacity");
        }

        var visit = new Visit(
            entryTime: _clock.CurrentTime,
            exitTime: null,
            attractionVisited: attraction,
            ticketUsed: ticket,
            visitor: _users.GetById(ticket.OwnerId) ?? throw new NotFoundException<User>(ticket.OwnerId))
        {
            VisitId = Guid.NewGuid(),
            TicketId = ticket.TicketId,
            UserId = ticket.OwnerId
        };

        _attractions.Update(attraction);
        _visits.Add(visit);

        _attractions.Save();
        _visits.Save();
    }

    public void ExitAttraction(Guid visitId)
    {
        var visit = _visits.GetById(visitId) ?? throw new NotFoundException<Visit>(visitId);
        var attraction = visit.AttractionVisited ?? throw new NotFoundException<Attraction>(visitId);

        if (visit.ExitTime is not null)
        {
            return;
        }

        attraction.Exit();
        visit.ExitTime = _clock.CurrentTime;

        _attractions.Update(attraction);
        _visits.Update(visit);
        _attractions.Save();
        _visits.Save();
    }

    public int GetVisitsBetweenDates(Guid attractionId, DateTimeOffset startDate, DateTimeOffset endDate)
    {
        var attraction = _attractions.GetById(attractionId) ?? throw new NotFoundException<Attraction>(attractionId);

        var visits = _visits.GetAll()
            .Where(v => v.AttractionVisited.AttractionId == attractionId &&
                       v.EntryTime >= startDate &&
                       v.EntryTime < endDate)
            .Count();

        return visits;
    }

    private static void EnsureAttractionAcceptsEntries(Attraction a)
    {
        if (!a.IsActive || a.HasActiveIncident)
        {
            throw new InvalidOperationException("Attraction not active or blocked by incident");
        }
    }

    private void EnsureTicketValidForToday(Ticket t)
    {
        var visitDate = t.VisitDate;
        if (visitDate.Date != _clock.CurrentTime.Date)
        {
            throw new ArgumentOutOfRangeException("Ticket not valid for today");
        }
    }

    private void EnsureMinimumAge(Ticket t, Attraction a)
    {
        var owner = _users.GetById(t.OwnerId);
        var age = owner.GetAge();
        if (age < a.MinimumAge)
        {
            throw new ArgumentOutOfRangeException(nameof(owner), "Minimum age not met");
        }
    }

    private static void EnsureAccessAllowed(Ticket t, Attraction a)
    {
        if (!t.ProvidesAccessToAttraction(a))
        {
            throw new ArgumentException("Access not allowed");
        }
    }
}
