namespace Domain;

public class Incidence(string reason)
{
    public string Reason { get; set; } = reason;
    public bool IsActive { get; set; } = true;

    public Guid Id { get; set; } = Guid.Empty;
}
