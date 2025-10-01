public interface IAccessService
{
    Guid EnterAttraction(Guid attractionId, Guid ticketId);
    void ExitAttraction(Guid visitId);
    int GetVisitsBetweenDates(Guid attractionId, DateTimeOffset startDate, DateTimeOffset endDate);
    IEnumerable<AttractionReportDto> GetAllAttractionsVisitsBetweenDates(DateTimeOffset startDate, DateTimeOffset endDate);
}
