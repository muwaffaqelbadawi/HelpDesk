using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Sectors.GetCurrent;

public sealed class GetUserSectorHandler
    : IQueryHandler<GetUserSectorQuery, GetUserSectorResponse>
{
    public Task<GetUserSectorResponse> HandleAsync(
        GetUserSectorQuery query,
        CancellationToken cancellationToken)
    {

        throw new NotImplementedException();
    }
}
