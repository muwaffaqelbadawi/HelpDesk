using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.Countries.Set;

public sealed class SetCountryHandler
    : ICommandHandler<SetCountryCommand, SetCountryResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetCountryHandler> _logger;

    public SetCountryHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetCountryHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetCountryResponse> HandleAsync(
        SetCountryCommand command,
        CancellationToken cancellationToken)
    {
        // user ID
        var userId = _userContext.GuidUserId;

        // Country ID
        var countryId = command.CountryId;

        // user repository
        var rows = await _userRepository.UpdateCountryAsync(
            userId,
            countryId,
            cancellationToken);

        if (rows == 0)
        {
            throw new UserNotFoundException();
        }

        // now
        var now = _dateTimeService.UtcNow;

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new CountrySetEvent(
                OccurredAt: now),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User: {userId} Country changed successfully",
            userId);

        return new SetCountryResponse();
    }
}
