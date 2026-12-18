using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.Countries.Get;

public sealed class GetUserCountryHandler
    : IQueryHandler<GetUserCountryQuery, GetUserCountryResponse>
{
    public Task<GetUserCountryResponse> HandleAsync(
        GetUserCountryQuery query,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
