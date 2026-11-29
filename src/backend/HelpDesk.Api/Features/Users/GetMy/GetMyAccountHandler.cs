using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.GetMy;

public sealed class GetMyAccountHandler(
    IUserContext userContext,
    IUserReader userReader,
    ILogger<GetMyAccountHandler> logger)
        : IQueryHandler<GetMyAccountResponse>
{
    public async Task<GetMyAccountResponse> HandleAsync(
        CancellationToken cancellationToken)
    {
        var userId = userContext.GuidUserId;

        var user = await userReader.GetByIdAsync(
            userId,
            cancellationToken);

        // Saucerful log
        logger.LogInformation(
            "User {UserId} retrieved their own account information.",
            userId);

        return new GetMyAccountResponse(user);
    }
}
