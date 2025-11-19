using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Event;

public class EventCreationDTO
{
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public DateTime Date { get; set; } = DateTime.Today;
    [Required]
    public TimeSpan Time { get; set; } = TimeSpan.Zero;
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Capacity must be greater or equal than zero.")]
    public int Capacity { get; set; } = 0;
    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Base price must be greater or equal than zero.")]
    public int AdditionalCost { get; set; } = 0;
}
