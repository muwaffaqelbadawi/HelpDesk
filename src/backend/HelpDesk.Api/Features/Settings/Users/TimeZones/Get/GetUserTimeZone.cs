using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.TimeZones.Get;

public sealed class GetUserTimeZone
    : ICommandHandler<GetUserTimeZoneQuery, GetUserTimeZoneResponse>
{
    public Task<GetUserTimeZoneResponse> HandleAsync(
        GetUserTimeZoneQuery command,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
