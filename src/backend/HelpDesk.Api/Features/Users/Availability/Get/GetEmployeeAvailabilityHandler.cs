using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Users.Availability.Get;

public sealed class GetEmployeeAvailabilityHandler
    : IQueryHandler<GetEmployeeAvailabilityResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserReader _userReader;
    private readonly ILogger<GetEmployeeAvailabilityHandler> _logger;

    public GetEmployeeAvailabilityHandler(
        IUserContext userContext,
        IUserReader userReader,
        ILogger<GetEmployeeAvailabilityHandler> logger)
    {
        _userContext = userContext;
        _userReader = userReader;
        _logger = logger;
    }

    public async Task<GetEmployeeAvailabilityResponse> HandleAsync(
        CancellationToken cancellationToken)
    {
        var userId = _userContext.GuidUserId;

        var availability = await _userReader.GetEmployeeAvailabilitiesAsync(
            userId,
            cancellationToken);

        _logger.LogInformation(
            "Retrieved availability for user: {userId}. Availability: {availability}",
            userId, availability);

        return new GetEmployeeAvailabilityResponse(availability);
    }
}
