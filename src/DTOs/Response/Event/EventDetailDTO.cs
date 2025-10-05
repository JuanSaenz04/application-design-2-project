namespace DTOs.Response.Event;

public record EventDetailDTO
(
    Guid EventId,
    string Name,
    DateTimeOffset Date,
    TimeSpan Time,
    int Capacity,
    int AdditionalCost
);
