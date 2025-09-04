namespace Domain;

public class Incidence
{
    public string Reason { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public Incidence(string reason)
    {
        Reason = reason;
    }
}
