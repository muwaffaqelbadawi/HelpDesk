using System.Globalization;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Infrastructure.Services.Time;

public sealed class TimeZoneService(ILogger<TimeZoneService> logger) : ITimeZoneService
{
    public string Convert(
        Guid userId,
        DateTimeOffset occurredAt,
        string? userTimeZone)
    {
        var time = occurredAt.ToString(
            "dd MMM yyyy, hh:mm tt zzz",
            CultureInfo.InvariantCulture);

        if (userTimeZone is not null)
        {
            try
            {
                var timeZone = TimeZoneInfo.FindSystemTimeZoneById(userTimeZone);

                var localChangeTime = TimeZoneInfo.ConvertTime(
                    occurredAt,
                    timeZone);

                time = localChangeTime.ToString(
                    "dd MMM yyyy, hh:mm tt zzz",
                    CultureInfo.InvariantCulture);
            }
            catch (TimeZoneNotFoundException exception)
            {
                logger.LogWarning(
                    exception,
                    "Time zone {TimeZone} was not found for user {UserId}. Using the original event timestamp.",
                    userTimeZone,
                    userId);
            }
            catch (InvalidTimeZoneException exception)
            {
                logger.LogWarning(
                    exception,
                    "Time zone {TimeZone} is invalid for user {UserId}. Using the original event timestamp.",
                    userTimeZone,
                    userId);
            }
        }

        return time;
    }
}
