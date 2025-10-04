namespace Services.Exceptions;

public class InvalidStrategyNameException(string strategyName)
    : Exception($"Strategy '{strategyName}' not found.")
{
}
