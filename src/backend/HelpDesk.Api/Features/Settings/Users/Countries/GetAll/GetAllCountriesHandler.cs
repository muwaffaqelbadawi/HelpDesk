using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.Countries.GetAll;

public sealed class GetAllCountriesHandler(
    IUserContext userContext,
    IUserReader userReader,
    ILogger<GetAllCountriesHandler> logger)
        : IQueryHandler<GetAllCountriesResponse>
{
    public async Task<GetAllCountriesResponse> HandleAsync(
        CancellationToken cancellationToken)
    {
        var userId = userContext.UserId;

        var countries = await userReader.GetAllCountriesAsync(cancellationToken);

        logger.LogInformation("All countries retrieved successfully by user: {userId}",
            userId);

        return new GetAllCountriesResponse(countries);
    }
}
