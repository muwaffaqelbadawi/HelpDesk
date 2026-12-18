using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.Languages.Get;

public sealed class GetUserLanguageHandler
    : IQueryHandler<GetUserLanguageQuery, GetUserLanguageResponse>
{
    public Task<GetUserLanguageResponse> HandleAsync(
        GetUserLanguageQuery query,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
