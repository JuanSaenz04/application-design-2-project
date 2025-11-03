namespace DTOs.Response.Visit;

public record VisitDTO(
    Guid VisitId,
    DateTimeOffset EntryTime,
    string AttractionName,
    string UserEmail
);
