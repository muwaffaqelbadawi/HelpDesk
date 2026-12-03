using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullArName.Get;

public sealed class GetFullArNameHandler(
    IUserContext userContext,
    IUserReader userReader,
    ILogger<GetFullArNameHandler> logger)
        : IQueryHandler<GetFullArNameResponse>
{
    public async Task<GetFullArNameResponse> HandleAsync(
        CancellationToken cancellationToken)
    {
        var userId = userContext.GuidUserId;

        var fullEnName = await userReader.GetFullEnNameAsync(
            userId,
            cancellationToken);

        var fullArName = await userReader.GetFullArNameAsync(
            userId,
            cancellationToken);

        var userInformation = new UserInformationData
        {
            FullEnName = string.IsNullOrWhiteSpace(fullEnName)
                ? fullArName
                : fullEnName,

            FullArName = string.IsNullOrWhiteSpace(fullArName)
                ? fullEnName
                : fullArName
        };

        logger.LogInformation("user: {userId} retrieved their FullArName",
            userId);

        return new GetFullArNameResponse(userInformation);
    }
}
