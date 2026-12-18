using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Branches.GetAll;

public sealed class GetAllBranchesHandler
    : ICommandHandler<GetAllBranchesResponse>
{
    public Task HandleAsync(
        GetAllBranchesResponse command,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
