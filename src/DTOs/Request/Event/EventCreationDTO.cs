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
    public int Capacity { get; set; } = 0;
    [Required]
    public int AdditionalCost { get; set; } = 0;
}
