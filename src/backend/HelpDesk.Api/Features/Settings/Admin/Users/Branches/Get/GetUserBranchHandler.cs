using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Branches.Get;

public sealed class GetUserBranchHandler(
    IUserContext userContext,
    IUserReader userReader,
    ILogger<GetUserBranchHandler> logger)
        : IQueryHandler<GetUserBranchQuery, GetUserBranchResponse>
{
    public async Task<GetUserBranchResponse> HandleAsync(
        GetUserBranchQuery query,
        CancellationToken cancellationToken)
    {
        var adminId = userContext.UserId;

        var branch = await userReader.GetUserBranchAsync(
            query.UserId,
            cancellationToken);

        logger.LogInformation("User branch retrieved successfully by admin: {AdminId}",
            adminId);

        return new GetUserBranchResponse(branch);
    }
}
