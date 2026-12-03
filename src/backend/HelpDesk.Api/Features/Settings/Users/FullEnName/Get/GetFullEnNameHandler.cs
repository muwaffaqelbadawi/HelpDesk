using HelpDesk.Features.Settings.Users.FullArName.Get;
using HelpDesk.Shared.DataAccess.Dtos;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullEnName.Get;

public sealed class GetFullEnNameHandler(
    IUserContext userContext,
    IUserReader userReader,
    ILogger<GetFullArNameHandler> logger)
        : IQueryHandler<GetFullEnNameResponse>
{
    public async Task<GetFullEnNameResponse> HandleAsync(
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

        logger.LogInformation("user: {userId} retrieved their FullEnName",
            userId);

        return new GetFullEnNameResponse(userInformation);
    }
}
