using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Status.Get;

public sealed class GetUserStatusHandler(
    IUserContext userContext,
    IUserReader userReader,
    ILogger<GetUserStatusHandler> logger)
        : IQueryHandler<GetUserStatusQuery, GetUserStatusResponse>
{
    public async Task<GetUserStatusResponse> HandleAsync(
        GetUserStatusQuery query,
        CancellationToken cancellationToken)
    {
        // Admin ID
        var adminId = userContext.UserId;
        var userId = query.UserId;

        var status = await userReader
            .GetStatusNameAsync(
                userId,
                cancellationToken);

        logger.LogInformation("User: {UserId} status retrieved by admin: {AdminId}",
            userId,
            adminId);

        return new GetUserStatusResponse(status);
    }
}
