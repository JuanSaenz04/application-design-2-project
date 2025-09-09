using Domain;

namespace DTOs.Response.Attraction;

public class AttractionCreationDto
{
    public string Name { get; set; } = string.Empty;
    public AttractionType Type { get; set; }
    public int Capacity { get; set; }
    public int MinimumAge { get; set; }
    public string Description { get; set; } = string.Empty;
}
