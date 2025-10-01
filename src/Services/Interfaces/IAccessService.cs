public interface IAccessService
{
    Guid EnterAttraction(Guid attractionId, Guid ticketId);
    void ExitAttraction(Guid visitId);
    int GetVisitsBetweenDates(Guid attractionId, DateTimeOffset startDate, DateTimeOffset endDate);
    Dictionary<Guid, int> GetAllAttractionsVisitsBetweenDates(DateTimeOffset startDate, DateTimeOffset endDate);
}
