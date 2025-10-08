using System.ComponentModel.DataAnnotations;

namespace DTOs.Request.Time;

public record SetTimeRequest([Required] DateTimeOffset TimeValue);
