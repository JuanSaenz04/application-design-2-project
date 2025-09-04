namespace Services.Interfaces;

public interface ITimeService
{
    DateTimeOffset CurrentTime { get; }

    void SetCurrentTime(DateTimeOffset newTime);
}
