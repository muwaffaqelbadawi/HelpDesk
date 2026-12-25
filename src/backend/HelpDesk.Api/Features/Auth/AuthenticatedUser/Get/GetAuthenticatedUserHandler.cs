using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Auth.AuthenticatedUser.Get;

public sealed class GetAuthenticatedUserHandler(
    IUserContext userContext,
    IUserReader userReader,
    ILogger<GetAuthenticatedUserHandler> logger)
        : IQueryHandler<GetAuthenticatedUserResponse>
{
    // Self service

    public async Task<GetAuthenticatedUserResponse> HandleAsync(
        CancellationToken cancellationToken)
    {
        var userId = userContext.GuidUserId;

        var authUserData = await userReader.GetAuthenticatedUserAsync(
            userId,
            cancellationToken);

        // Successful log
        logger.LogInformation("Authenticated user {user} data retrieved successfully",
            userId);

        return new GetAuthenticatedUserResponse(authUserData);
    }
}
