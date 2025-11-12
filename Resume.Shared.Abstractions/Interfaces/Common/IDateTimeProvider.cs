namespace Resume.Shared.Abstractions.Interfaces.Common;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    DateTime Now { get; }
}
