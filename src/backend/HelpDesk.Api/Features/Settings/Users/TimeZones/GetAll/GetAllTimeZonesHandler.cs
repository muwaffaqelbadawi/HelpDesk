using HelpDesk.Features.Settings.Users.Languages.GetAll;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.TimeZones.GetAll;

public sealed class GetAllTimeZonesHandler(
    ITimeZoneCacheStore timeZoneCacheStore,
    IUserContext userContext,
    ILogger<GetAllLanguagesHandler> logger)
        : IQueryHandler<GetAllTimeZonesResponse>
{
    public async Task<GetAllTimeZonesResponse> HandleAsync(
        CancellationToken cancellationToken)
    {
        var userId = userContext.UserId;

        var timeZones = await timeZoneCacheStore.GetAsync(
            cancellationToken);

        logger.LogInformation("All TimeZones retrieved successfully by user: {userId}",
            userId);

        return new GetAllTimeZonesResponse(timeZones);
    }
}
