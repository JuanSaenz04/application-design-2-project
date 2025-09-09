using Domain;

namespace DTOs.Response.Attraction;

public class AttractionSummaryDto
{
    public Guid AttractionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public AttractionType Type { get; set; }
    public int MinimumAge { get; set; }
    public bool IsActive { get; set; }
}
