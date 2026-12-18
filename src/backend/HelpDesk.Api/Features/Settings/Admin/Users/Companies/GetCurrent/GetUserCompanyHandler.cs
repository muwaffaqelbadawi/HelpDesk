using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Companies.GetCurrent;

public sealed class GetUserCompanyHandler
    : ICommandHandler<GetUserCompanyQuery, GetUserCompanyResponse>
{
    public Task<GetUserCompanyResponse> HandleAsync(
        GetUserCompanyQuery command,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
