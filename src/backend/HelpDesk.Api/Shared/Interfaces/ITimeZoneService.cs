namespace HelpDesk.Shared.Interfaces;

public interface ITimeZoneService
{
    string Convert(
        Guid userId,
        DateTimeOffset occurredAt,
        string? userTimeZone);
}
