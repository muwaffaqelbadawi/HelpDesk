using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.Languages.GetAll;

public sealed class GetAllLanguagesHandler(
    ILanguageCacheStore languageCacheStore,
    IUserContext userContext,
    ILogger<GetAllLanguagesHandler> logger)
        : IQueryHandler<GetAllLanguagesResponse>
{
    public async Task<GetAllLanguagesResponse> HandleAsync(
        CancellationToken cancellationToken)
    {
        var userId = userContext.UserId;

        var languages = await languageCacheStore.GetAsync(
            cancellationToken);

        logger.LogInformation("All languages retrieved successfully by user: {userId}",
            userId);

        return new GetAllLanguagesResponse(languages);
    }
}
