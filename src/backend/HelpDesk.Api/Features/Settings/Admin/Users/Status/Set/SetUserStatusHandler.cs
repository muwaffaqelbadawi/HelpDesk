using HelpDesk.Shared.Exceptions;
using HelpDesk.Shared.Interfaces;

namespace HelpDesk.Features.Settings.Admin.Users.Status.Set;

public sealed class SetUserStatusHandler
    : ICommandHandler<SetUserStatusCommand, SetUserStatusResponse>
{
    private readonly IUserContext _userContext;
    private readonly IUserRepository _userRepository;
    private readonly IUserReader _userReader;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly ILogger<SetUserStatusHandler> _logger;

    public SetUserStatusHandler(
        IUserContext userContext,
        IUserRepository userRepository,
        IUserReader userReader,
        IDateTimeService dateTimeService,
        IDomainEventDispatcher dispatcher,
        ILogger<SetUserStatusHandler> logger)
    {
        _userContext = userContext;
        _userRepository = userRepository;
        _userReader = userReader;
        _dateTimeService = dateTimeService;
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public async Task<SetUserStatusResponse> HandleAsync(
        SetUserStatusCommand command,
        CancellationToken cancellationToken)
    {
        // updater ID
        var updaterId = _userContext.GuidUserId;

        // user ID
        var userId = command.UserId;

        // status ID
        var statusId = command.StatusId;

        var user = await _userReader.GetUserWithStatusAsync(
            userId,
            cancellationToken)
                ?? throw new UserNotFoundException();

        // update status status
        var rows = await _userRepository.UpdateStatusAsync(
            userId,
            statusId,
            cancellationToken);

        if (rows == 0)
        {
            _logger.LogWarning(
                "Cannot update the user: {UserId} status.",
                userId);

            throw new UserNotFoundException();
        }

        var newStatus = await _userReader.GetStatusNameAsync(
            userId,
            cancellationToken)
                ?? throw new UserNotFoundException();

        var previousStatus = user.Status?.Name;

        // Domain event
        await _dispatcher.DispatchAsync(
            @event: new UserStatusSetEvent(
                UpdaterId: updaterId,
                UserId: userId,
                PreviousStatus: previousStatus,
                NewStatus: newStatus,
                User: user,
                OccurredAt: _dateTimeService.UtcNow),
            cancellationToken: cancellationToken);

        // Successful log
        _logger.LogInformation(
            "User {UserId} status changed from {PreviousStatus} to {NewStatus} by {UpdaterId}",
            userId,
            previousStatus ?? "Unassigned",
            newStatus,
            updaterId);

        return new SetUserStatusResponse(newStatus);
    }
}
