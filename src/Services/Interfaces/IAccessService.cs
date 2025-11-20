using DTOs.Response.Visit;

public interface IAccessService
{
    Guid EnterAttraction(Guid attractionId, Guid ticketId);
    void ExitAttraction(Guid visitId);
    IEnumerable<AttractionReportDto> GetAllAttractionsVisitsBetweenDates(DateTimeOffset startDate, DateTimeOffset endDate);
    IEnumerable<VisitDTO> GetAllUnexitedVisits();
}
