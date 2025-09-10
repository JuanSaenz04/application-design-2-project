namespace DTOs.Response.Event;

public record EventDetailDTO
(
    Guid EventId,
    string Name,
    DateTime Date,
    TimeSpan Time,
    int Capacity,
    int AdditionalCost
);

// TODO: add List<AttractionDTO> Attractions { get; set; } = [];
