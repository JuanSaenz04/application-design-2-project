using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Attraction;

public class AttractionCreationDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = string.Empty;

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Capacity must be greater or equal than zero.")]
    public int Capacity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Minimum age cannot be negative.")]
    public int MinimumAge { get; set; }

    public string Description { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
