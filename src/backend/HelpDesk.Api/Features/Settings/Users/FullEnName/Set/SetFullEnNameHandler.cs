using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Users.FullEnName.Set;

public sealed class SetFullEnNameHandler
    : ICommandHandler<SetFullEnNameCommand, SetFullEnNameResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetFullEnNameHandler> _logger;

    public SetFullEnNameHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetFullEnNameHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetFullEnNameResponse> HandleAsync(
        SetFullEnNameCommand command,
        CancellationToken cancellationToken)
    {
        var userId = _userContext.GuidUserId;

        // FullEnName ID
        var fullEnName = command.FullEnName;

        // update FullEnName
        var updatedUserFullEnNameRows = await _userRepository.UpdateFullEnNameAsync(
            userId,
            fullEnName,
            cancellationToken);

        if (updatedUserFullEnNameRows == 0)
        {
            _logger.LogWarning(
                "Cannot update the FullEnName because the user: {userId} does not have an associated employee record.",
                userId);

            throw new EmployeeNotFoundException();
        }

        // now
        var now = _dateTimeService.UtcNow;

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new SetFullEnNameEvent(
                OccurredAt: now),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation("User: {userId} FullEnName changed successfully",
            userId);

        return new SetFullEnNameResponse();
    }
}
