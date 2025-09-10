namespace DTOs.Response.Attraction;

public class AttractionSummaryDto
{
    public Guid AttractionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Type { get; set; } = string.Empty;
    public int MinimumAge { get; set; }
    public bool IsActive { get; set; }
}
