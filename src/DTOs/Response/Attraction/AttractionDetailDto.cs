using Domain;
using DTOs.Response.Incident;

namespace DTOs.Response.Attraction;

public class AttractionDetailDto
{
    public Guid AttractionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public AttractionType Type { get; set; }
    public int MinimumAge { get; set; }
    public int Capacity { get; set; }
    public int Occupancy { get; set; }
    public int RemainingCapacity { get; set; }
    public bool IsActive { get; set; }
    public bool HasActiveIncidence { get; set; }
    public List<IncidentDto> Incidents { get; set; } = [];
}
