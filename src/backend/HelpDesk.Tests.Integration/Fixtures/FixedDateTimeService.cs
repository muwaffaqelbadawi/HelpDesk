using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Fixtures;

public sealed class FixedDateTimeService(DateTimeOffset now) : IDateTimeService
{
    public DateTimeOffset UtcNow => now;
    public DateTime UtcNowDateTime => now.UtcDateTime;
}
