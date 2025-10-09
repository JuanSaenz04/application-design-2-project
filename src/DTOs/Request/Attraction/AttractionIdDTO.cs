using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Attraction;

public class AttractionIdDTO
{
    [Required]
    public Guid AttractionId { get; set; }
}
