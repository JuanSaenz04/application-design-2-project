namespace DTOs.Response.Filters;

public class ExceptionFilterResponseDTO
{
    public bool ExecutionSuccessful { get; set; }
    public string Message { get; set; } = string.Empty;
}
