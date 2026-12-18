using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.Languages.Set;

public sealed class SetUserLanguageHandler
    : ICommandHandler<SetUserLanguageCommand, SetUserLanguageResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetUserLanguageHandler> _logger;

    public SetUserLanguageHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetUserLanguageHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetUserLanguageResponse> HandleAsync(
        SetUserLanguageCommand command,
        CancellationToken cancellationToken)
    {
        // user ID
        var userId = _userContext.GuidUserId;

        // Preferred language ID
        var preferredLanguageId = command.PreferredLanguageId;

        // user repository
        var updatedUserPreferredLanguageRows = await _userRepository.UpdatePreferredLanguageAsync(
            userId,
            preferredLanguageId,
            cancellationToken);

        // now
        var now = _dateTimeService.UtcNow;

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new UserLanguageSetEvent(
                OccurredAt: now),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User: {userId} Language changed successfully",
            userId);

        return new SetUserLanguageResponse();
    }
}
