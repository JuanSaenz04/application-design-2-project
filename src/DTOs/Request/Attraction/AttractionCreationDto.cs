using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Attraction;

public class AttractionCreationDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = string.Empty;

    [Required]
    public int Capacity { get; set; }

    public int MinimumAge { get; set; }

    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
